using webapi.Dto;
using webapi.Dto.DtoFile;
using webapi.Models;

namespace webapi.Service
{
    public interface IGalleryItemService : ICrudAppService<GalleryItem, GalleryItemDto, GalleryItemDtoFile, int>
    {
    }
}
