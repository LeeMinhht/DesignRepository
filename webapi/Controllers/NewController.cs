using AutoMapper;
using Marik_aspnet.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using webapi.Dto;
using webapi.Dto.DtoFile;
using webapi.Logging;
using webapi.Models;
using webapi.Repositories;
using webapi.Service;

namespace webapi.Controllers
{
    [Route("api/news")]
    [ApiController]
    public class NewController : ControllerBase
    {
        private readonly INewService _newService;
        private readonly ILogging _logging;
        private IMapper _mapper;
        public static int PAGE_SIZE { get; set; } = 3;
        public NewController(INewService newService, ILogging logging, IMapper mapper)
        {
            _newService = newService;
            _logging = logging;
            _mapper = mapper;
        }
        //Get All
        [HttpGet]
        public async Task <IActionResult> getAll()
        {
            try
            {
                _logging.Log("getting all News", "");
                return Ok(_newService.GetAllItem());
            }
            catch (Exception ex)
            {
                _logging.Log("getting all News failed", "error");
                return StatusCode(400,ex.Message);
            }
        }

        //Delete by id
        [HttpGet("{id:int}")]
        public async Task <IActionResult> getById(int id)
        {
            if (id <= 0)
            {
                _logging.Log("getting News failed with ID - " + id, "warning");
                return BadRequest();
            }
            
            try
            {
                NewDto newDto = await _newService.GetByIdAsync(id);
                if(newDto != null) {
                    _logging.Log("getting News with ID - " + id, " ");
                    return Ok(_newService.GetByIdAsync(id));
                }
                _logging.Log("getting News failed with ID - " + id, " ");
                return BadRequest();
            }
            catch (Exception ex)
            {
                _logging.Log("getting News failed with ID - " + id, "warning");
                return StatusCode(400, ex.Message);
            }
        }
        //Delete by id
        [HttpDelete("{id:int}")]
        public async Task <IActionResult> DeleteById(int id)
        {
            try
            {
                bool isDeleted = await _newService.DeleteAsync(id);
                if (isDeleted)
                {
                    _logging.Log("Delete News successfully with ID - " + id, " ");
                    return Ok();
                }
                _logging.Log("getting News failed with ID - " + id, " ");
                return BadRequest();
            }
            catch (Exception ex)
            {
                _logging.Log("Delete News failed with ID - " + id, "error");
                return StatusCode(400, ex.Message);
            }
        }

        //Update by id
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateById(int id, [FromForm] NewsDtoFile newi)
        {
            try
            {
                NewDto updatedNews = await _newService.UpdateAsync(id, newi);
                if (updatedNews != null)
                {
                    _logging.Log("Update News successfully with ID - " + id, " ");
                    return Ok(updatedNews);
                }
                _logging.Log("Update News failed with ID - " + id, " ");
                return BadRequest();
            }
            catch (Exception ex)
            {
                _logging.Log("Update News failed with ID - " + id, "error");
                return StatusCode(400, ex.Message);
            }

        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] NewsDtoFile newi)
        {
            try
            {
                _logging.Log("Create News successfully ", " ");
                return Ok(await _newService.CreateAsync(newi));
            }
            catch (Exception ex)
            {
                _logging.Log("Create News failed ", "error");
                return StatusCode(400, ex.Message);
            }
        }

        //Get Count
        [HttpGet("getTotalPage")]
        public async Task<IActionResult> GetCountNews()
        {
            var count = _newService.GetCount();
            var totalPage = count / PAGE_SIZE;
            if (count % PAGE_SIZE != 0)
            {
                totalPage += 1;
            }
            _logging.Log("Getting total page", " ");
            return Ok(totalPage);
        }

        //Pagging
        [HttpGet("pagging/{pageIndex:int}")]
        public async Task<IActionResult> Paging(int pageIndex)
        {
            try
            {
                var allNews = await _newService.GetAllItem();
                List<New> items = _mapper.Map<List<New>>(allNews);
                var result = PagedList<New>.Create(items, pageIndex,PAGE_SIZE);
                _logging.Log("getting News with pageIndex - " + pageIndex, "");
                return Ok(result);

            }
            catch (Exception ex)
            {
                _logging.Log("getting News error with pageIndex - " + pageIndex, "error");
                return StatusCode(400, ex.Message);
            }
        }

    }
}
