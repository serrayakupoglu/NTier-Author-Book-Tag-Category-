using AutoMapper;
using Project.Bll.Dtos;
using Project.Bll.Managers.Abstracts;
using Project.Dal.Repositories.Abstracts;
using Project.Entities.Models;
using static Project.Bll.Delegates.ErrorHandlerDelegate;

namespace Project.Bll.Managers.Concreates
{
    public class BookManager:BaseManager<BookDto,Book>,IBookManager
    {
        private readonly IBookRepository _repository;
        private readonly IMapper _mapper;
        public BookManager(IBookRepository repository,IMapper mapper, ErrorHandler handler):base(repository, mapper, handler)
        {
            _repository = repository;
            _mapper = mapper;
        }
    }
}
