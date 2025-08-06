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
    public class ycpsController : Controller
    {
        private readonly votecontext _context;

        public ycpsController(votecontext context)
        {
            _context = context;
        }

        // GET: ycps
        public async Task<IActionResult> Index()
        {
            return View(await _context.obj2.ToListAsync());
        }

        // GET: ycps/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ycp = await _context.obj2
                .FirstOrDefaultAsync(m => m.Id == id);
            if (ycp == null)
            {
                return NotFound();
            }

            return View(ycp);
        }

        // GET: ycps/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: ycps/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,age,voted")] ycp ycp)
        {
            if (ModelState.IsValid)
            {
                _context.Add(ycp);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(ycp);
        }

        // GET: ycps/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ycp = await _context.obj2.FindAsync(id);
            if (ycp == null)
            {
                return NotFound();
            }
            return View(ycp);
        }

        // POST: ycps/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,age,voted")] ycp ycp)
        {
            if (id != ycp.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ycp);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ycpExists(ycp.Id))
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
            return View(ycp);
        }

        // GET: ycps/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ycp = await _context.obj2
                .FirstOrDefaultAsync(m => m.Id == id);
            if (ycp == null)
            {
                return NotFound();
            }

            return View(ycp);
        }

        // POST: ycps/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ycp = await _context.obj2.FindAsync(id);
            if (ycp != null)
            {
                _context.obj2.Remove(ycp);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ycpExists(int id)
        {
            return _context.obj2.Any(e => e.Id == id);
        }
    }
}
