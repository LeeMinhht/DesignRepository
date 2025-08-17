using webapi.Dto;
using webapi.Dto.DtoFile;
using webapi.Models;

namespace webapi.Service
{
    public interface IDocumentGalleryService : ICrudAppService<
        DocumentGallery, DocumentGalleryDto, DocumentGalletyDtoFile, int>
    {
    }
}
