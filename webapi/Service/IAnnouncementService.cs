using webapi.Dto;
using webapi.Dto.DtoFile;
using webapi.Models;

namespace webapi.Service
{
    public interface IAnnouncementService : ICrudAppService<
        Announcement, AnnouncementDto, AnnouncementDtoFile, int>
    {
    }
}
