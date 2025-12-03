using AutoMapper;
using Project.Bll.Dtos;
using Project.Bll.Managers.Abstracts;
using Project.Dal.Repositories.Abstracts;
using Project.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Project.Bll.Delegates.ErrorHandlerDelegate;

namespace Project.Bll.Managers.Concreates
{
    public class AuthorManager: BaseManager<AuthorDto,Author>, IAuthorManager
    {
        private readonly IAuthorRepository _repository;
        private readonly IMapper _mapper;
        public AuthorManager(IAuthorRepository repository, IMapper mapper, ErrorHandler handler) : base(repository,mapper, handler) 
        {
            _repository= repository;
            _mapper= mapper;
        }
    }
}
