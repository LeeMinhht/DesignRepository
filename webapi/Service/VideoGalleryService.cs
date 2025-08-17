using AutoMapper;
using webapi.Context;
using webapi.Dto;
using webapi.Dto.DtoFile;
using webapi.Models;
using webapi.Repositories;
using webapi.Utills;

namespace webapi.Service
{
    public class VideoGalleryService : CrudAppService<VideoGallery, VideoGalleryDto, VideoDtoFile, int>, IVideoGalleryService
    {
        private readonly IVideoGalleryRepository _videoGalleryRepository;
        private readonly IMapper _mapper;
        public VideoGalleryService(IMapper mapper, IVideoGalleryRepository videoGalleryRepository) : base(videoGalleryRepository, mapper)
        {
            _mapper = mapper;
            _videoGalleryRepository = videoGalleryRepository;
        }
    }
}
