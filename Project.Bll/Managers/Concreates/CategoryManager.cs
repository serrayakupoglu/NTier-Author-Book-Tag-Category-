using AutoMapper;
using Project.Bll.Dtos;
using Project.Bll.Managers.Abstracts;
using Project.Dal.Repositories.Abstracts;
using Project.Entities.Models;
using static Project.Bll.Delegates.ErrorHandlerDelegate;

namespace Project.Bll.Managers.Concreates
{
    public class CategoryManager:BaseManager<CategoryDto,Category>, ICategoryManager
    {
        private readonly ICategoryRepository _repository;
        private readonly IMapper _mapper;
        public CategoryManager(ICategoryRepository repository,IMapper mapper, ErrorHandler handler) :base(repository,mapper,handler) 
        {
            _repository = repository;  
            _mapper = mapper;
        }
    }
}
