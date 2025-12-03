using Project.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Validatior.Models.ResoponseModels.Authors
{
    public class AuthorResponseModel
    {
        public string AuthorName { get; set; }
        public DataStatus Status { get; set; }
    }
}
