using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Codefirstsample.Models
{
    public class category
    {
        [Key]
        public int CategoryId { get; set; }
        public string? CategoryName { get; set; }
        // set navigation property
        public IList<Product> Product { get; set; }
    }
}
