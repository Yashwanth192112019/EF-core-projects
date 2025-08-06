using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using codefirstproject.Models;

namespace codefirstproject.Controllers
{
    public class tdpsController : Controller
    {
        private readonly votecontext _context;

        public tdpsController(votecontext context)
        {
            _context = context;
        }

        // GET: tdps
        public async Task<IActionResult> Index()
        {
            return View(await _context.obj1.ToListAsync());
        }

        // GET: tdps/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tdp = await _context.obj1
                .FirstOrDefaultAsync(m => m.Id == id);
            if (tdp == null)
            {
                return NotFound();
            }

            return View(tdp);
        }

        // GET: tdps/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: tdps/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,age,voted")] tdp tdp)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tdp);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(tdp);
        }

        // GET: tdps/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tdp = await _context.obj1.FindAsync(id);
            if (tdp == null)
            {
                return NotFound();
            }
            return View(tdp);
        }

        // POST: tdps/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,age,voted")] tdp tdp)
        {
            if (id != tdp.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tdp);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!tdpExists(tdp.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(tdp);
        }

        // GET: tdps/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tdp = await _context.obj1
                .FirstOrDefaultAsync(m => m.Id == id);
            if (tdp == null)
            {
                return NotFound();
            }

            return View(tdp);
        }

        // POST: tdps/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tdp = await _context.obj1.FindAsync(id);
            if (tdp != null)
            {
                _context.obj1.Remove(tdp);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool tdpExists(int id)
        {
            return _context.obj1.Any(e => e.Id == id);
        }
    }
}
