using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Entities.Models
{
    public class Book : BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }


       
        public int AuthorId { get; set; }
        public Author Author { get; set; }


       
        public int CategoryId { get; set; }
        public Category Category { get; set; }


        
        public ICollection<BookTag> BookTags { get; set; } = new List<BookTag>();
    }
}
