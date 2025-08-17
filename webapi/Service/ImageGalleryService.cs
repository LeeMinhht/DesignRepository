using AutoMapper;
using webapi.Context;
using webapi.Dto;
using webapi.Dto.DtoFile;
using webapi.Models;
using webapi.Repositories;
using webapi.Utills;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace webapi.Service
{
    public class ImageGalleryService : CrudAppService<ImageGallery, ImageGalleryDto, ImageGalleryDtoFile,int>, IImageGalleryService
    {
        private readonly IImageGalleryRepository _repository;
        private readonly IMapper _mapper;

        public ImageGalleryService(IImageGalleryRepository imageGalleryRepository, IMapper mapper) : base(imageGalleryRepository, mapper)
        {
            _repository = imageGalleryRepository;
            _mapper = mapper;
        }
    }
}
