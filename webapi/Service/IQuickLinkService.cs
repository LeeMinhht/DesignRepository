using webapi.Dto;
using webapi.Dto.DtoFile;
using webapi.Models;

namespace webapi.Service
{
    public interface IQuickLinkService : ICrudAppService<QuickLinks, QuickLinkDto, QuickLinkDtoFile, int>
    {
    }
}
