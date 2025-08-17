using webapi.Dto;
using webapi.Dto.DtoFile;
using webapi.Models;

namespace webapi.Service
{
    public interface INewService : ICrudAppService<New, NewDto, NewsDtoFile, int>
    {
    }
}
