using AutoMapper;
using Project.Bll.Dtos;
using Project.Bll.Managers.Abstracts;
using Project.Dal.Repositories.Abstracts;
using Project.Entities.Models;
using static Project.Bll.Delegates.ErrorHandlerDelegate;

namespace Project.Bll.Managers.Concreates
{
    public class BookTagManager:BaseManager<BookTagDto,BookTag>,IBookTagManager
    {
        private readonly IBookTagRepository _repository;
        private readonly IMapper _mapper;
        public BookTagManager(IBookTagRepository repository, IMapper mapper, ErrorHandler handler) : base(repository, mapper, handler) 
        {
            _repository= repository;
            _mapper= mapper;
        }
    }
}
