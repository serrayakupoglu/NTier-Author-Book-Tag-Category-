using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Project.Bll.Dtos;
using Project.Entities.Models;

namespace Project.Bll.MappingProfiles
{
    public class DtoMappingProfile: Profile
    {
        public DtoMappingProfile() 
        {
            CreateMap<Author, AuthorDto>().ReverseMap();
            CreateMap<Category, CategoryDto>().ReverseMap();
            CreateMap<Tag, TagDto>().ReverseMap();
            CreateMap<BookTag, BookTagDto>().ReverseMap();
        }
    }
}
