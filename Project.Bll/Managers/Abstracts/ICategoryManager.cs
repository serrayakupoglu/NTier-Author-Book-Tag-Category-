using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.Bll.Dtos;
using Project.Entities.Models;

namespace Project.Bll.Managers.Abstracts
{
    public interface ICategoryManager:IManager<CategoryDto,Category>
    {
    }
}
