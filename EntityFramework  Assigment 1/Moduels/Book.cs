using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityFramework__Assigment_1.Moduels
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public decimal Price { get; set; }
        public int Pages { get; set; }
        public DateTime PublishedYear { get; set; }
        public bool IsInStock { get; set; }
        public string ISBN { get; set; }
    }
}
