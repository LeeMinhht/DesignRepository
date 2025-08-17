using AutoMapper;
using webapi.Context;
using webapi.Dto;
using webapi.Dto.DtoFile;
using webapi.Models;
using webapi.Repositories;
using webapi.Utills;

namespace webapi.Service
{
    public class QuickLinkService : CrudAppService<QuickLinks, QuickLinkDto, QuickLinkDtoFile, int>, IQuickLinkService
    {
        private readonly IQuickLinkRepository _repository;
        private readonly IMapper _mapper;

        public QuickLinkService(IQuickLinkRepository repository, IMapper mapper) : base(repository, mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
    }
}
