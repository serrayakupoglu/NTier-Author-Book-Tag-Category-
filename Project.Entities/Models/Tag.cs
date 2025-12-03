using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Entities.Models
{
    public class Tag:BaseEntity
    {
        public string TagName { get; set; }

        public ICollection<BookTag> BookTags { get; set; } = new List<BookTag>();
    }
}
