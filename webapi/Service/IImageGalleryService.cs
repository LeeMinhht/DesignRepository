using webapi.Dto;
using webapi.Dto.DtoFile;
using webapi.Models;

namespace webapi.Service
{
    public interface IImageGalleryService : ICrudAppService<ImageGallery,ImageGalleryDto, ImageGalleryDtoFile, int>
    {
    }
}
