using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.Entities.Models;
using Project.Bll.Dtos;
namespace Project.Bll.Managers.Abstracts
{
    public interface ITagManager:IManager<TagDto, Tag>
    {
    }
}
