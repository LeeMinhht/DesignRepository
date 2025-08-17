using AutoMapper;
using webapi.Context;
using webapi.Dto;
using webapi.Dto.DtoFile;
using webapi.Models;
using webapi.Repositories;

namespace webapi.Service
{
    public class HowDoIService : CrudAppService<HowDoI, HowDoIDto, HowDoIDtoFile, int>, IHowDoIService
    {
        private readonly  IHowDoIRepository _repository;
        private readonly IMapper _mapper;

        public HowDoIService(IHowDoIRepository repository, IMapper mapper) : base(repository, mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
    }
}
