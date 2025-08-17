using AutoMapper;
using webapi.Context;
using webapi.Dto;
using webapi.Dto.DtoFile;
using webapi.Models;
using webapi.Repositories;
using webapi.Utills;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace webapi.Service
{
    public class AnnouncementService : CrudAppService<
        Announcement, AnnouncementDto, AnnouncementDtoFile, int>, IAnnouncementService
    {
        private readonly IAnnouncementRepository _repository;
        private readonly IMapper _mapper;

        public AnnouncementService(IAnnouncementRepository repository, IMapper mapper) : base(repository, mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
    }
}
