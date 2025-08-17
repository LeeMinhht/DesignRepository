using webapi.Dto;
using webapi.Dto.DtoFile;
using webapi.Models;

namespace webapi.Service
{
    public interface IVideoGalleryService : ICrudAppService<VideoGallery,VideoGalleryDto, VideoDtoFile, int>
    {
    }
}
