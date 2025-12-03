using Project.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Validatior.Models.ResoponseModels.Books
{
    public class BookResponseModel
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public DataStatus Status { get; set; }
    }
}
