using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using prac2.Models;

namespace prac2
{
    internal class Class1
    {
        public static void Main(string[] args)
        {
            LibraryDbContext obj = new LibraryDbContext();
            foreach (Author em in obj.Authors)
            {
                Console.WriteLine(em.AuthorId + " " + em.Name + " " + em.Bio + " " );
            }

            foreach (Book em in obj.Books)
            {
                Console.WriteLine(em.BookId+ " " + em.AuthorId+ " " + em.Author+ " " + em.Title);
            }

            foreach (Category em in obj.Categories)
            {
                Console.WriteLine(em.CategoryId+ " " + em.CategoryName+ " ");
            }
        }
    }
}
