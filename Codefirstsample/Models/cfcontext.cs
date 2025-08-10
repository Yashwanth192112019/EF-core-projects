using Microsoft.EntityFrameworkCore;

namespace Codefirstsample.Models
{
    public class cfcontext : DbContext
    {
        public DbSet<Product> products { get; set; }
        public DbSet<category> categories { get; set; }

        public cfcontext(DbContextOptions<cfcontext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("data source = YASH_MALLADI; database = new0; integrated security = true; trustservercertificate = true;");
        }


    }
}
