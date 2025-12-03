using AutoMapper;
using Project.Bll.Dtos;
using Project.Validatior.Models.RequestModels.Authors;
using Project.Validatior.Models.RequestModels.Books;
using Project.Validatior.Models.RequestModels.Tags;
using Project.Validatior.Models.ResoponseModels.Authors;
using Project.Validatior.Models.ResoponseModels.Books;
using Project.Validatior.Models.ResoponseModels.Tags;
using Project.Validator.Models.RequestModels.Categories;
using Project.Validator.Models.ResoponseModels.Categories;


namespace Project.WebApi.MappingProfiles
{
    public class VmMappingProfile:Profile
    {
        public VmMappingProfile()
        {
            CreateMap<CreateCategoryRequestModel, CategoryDto>();
            CreateMap<UpdateCategoryRequestModel, CategoryDto>();
            CreateMap<CategoryDto, CategoryResponseModel>(); 
            
            CreateMap<CreateBookRequestModel, BookDto>();
            CreateMap<UpdateBookRequestModel, BookDto>();
            CreateMap<BookDto, BookResponseModel>();           
            
            CreateMap<CreateTagRequestModel, TagDto>();
            CreateMap<UpdateTagRequestModel, TagDto>();
            CreateMap<TagDto, TagResponseModel>();           
            
            CreateMap<CreateAuthorRequestModel, AuthorDto>();
            CreateMap<UpdateAuthorModel, AuthorDto>();
            CreateMap<TagDto, AuthorResponseModel>();
        }
    }
}
