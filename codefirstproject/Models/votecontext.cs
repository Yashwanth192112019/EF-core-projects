using codefirstproject.Models;
using Microsoft.EntityFrameworkCore;

namespace codefirstproject.Models
{
    public class votecontext : DbContext
    {
     

        public votecontext(DbContextOptions<votecontext> options) : base(options)
        {

        }

        public DbSet<tdp> obj1 { get; set; }

        public DbSet<ycp> obj2 { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("data source = YASH_MALLADI; database = new1; integrated security = true; trustservercertificate = true;");
        }


    }

}
