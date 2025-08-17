using webapi.Dto;
using webapi.Dto.DtoFile;
using webapi.Models;

namespace webapi.Service
{
    public interface IHowDoIService :ICrudAppService<HowDoI, HowDoIDto,HowDoIDtoFile, int>
    {
    }
}
