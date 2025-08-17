using AutoMapper;
using webapi.Context;
using webapi.Dto;
using webapi.Dto.DtoFile;
using webapi.Models;
using webapi.Repositories;
using webapi.Utills;

namespace webapi.Service
{
    public class NewService : CrudAppService<New, NewDto, NewsDtoFile, int>, INewService
    {
        private readonly IMapper _mapper;
        private readonly INewRepository _newsReposiory;
        public NewService(IMapper mapper,INewRepository newsRepository) : base(newsRepository, mapper)
        {
            _mapper = mapper;
            _newsReposiory = newsRepository;
        }
    }
}
