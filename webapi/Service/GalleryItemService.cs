using AutoMapper;
using webapi.Context;
using webapi.Dto;
using webapi.Dto.DtoFile;
using webapi.Models;
using webapi.Repositories;
using webapi.Utills;

namespace webapi.Service
{
    public class GalleryItemService : CrudAppService<GalleryItem, GalleryItemDto, GalleryItemDtoFile, int>, IGalleryItemService
    {
        private readonly IGalleryItemRepository _repository;
        private readonly IMapper _mapper;

        public GalleryItemService(IGalleryItemRepository repository, IMapper mapper) : base(repository, mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
    }
}
