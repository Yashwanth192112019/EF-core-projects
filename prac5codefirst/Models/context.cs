using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace prac5codefirst.Models
{
    public partial class context : DbContext
    {
        public context() { }

        public context(DbContextOptions<context> options) : base(options) 
        {

        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) 
            => optionsBuilder.UseSqlServer("data source = YASH_MALLADI; database = LibraryDB; integrated security = true; trustservercertificate = true;");

        public DbSet<Animal>  animals { get; set; }
        public DbSet<Bird> birds { get; set; }

    }
}
