using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prac5codefirst.Models
{
    public class Bird
    {
        public int Id { get; set; } // PRIMARY KEY
        public string name { get; set; }
        public int age { get; set; }
        public bool active { get; set; }
    }
}
