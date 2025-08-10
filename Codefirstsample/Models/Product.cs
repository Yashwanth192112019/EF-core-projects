using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Codefirstsample.Models
{
    public class Product
    {
        [Key] //Data annotations
        public int prodid { get; set; }
        public string prodName { get; set; }

        public string category { get; set; }
        public int catId{ get; set; }
        public decimal price { get; set; }
        //set Navigation Property
        [ForeignKey("catId")]
        public category Category { get; set; }
    }
}
