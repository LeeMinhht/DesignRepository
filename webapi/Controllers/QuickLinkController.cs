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
    [Route("api/quickLink")]
    [ApiController]
    public class QuickLinkController : ControllerBase
    {
        private readonly IQuickLinkService _quickLink;
        private readonly ILogging _logging;
        private IMapper _mapper;
        public static int PAGE_SIZE { get; set; } = 3;
        public QuickLinkController(IQuickLinkService quickLink, ILogging logging, IMapper mapper)
        {
            _quickLink = quickLink;
            _logging = logging;
            _mapper = mapper;
        }
        //Get All
        [HttpGet]
        public async Task <IActionResult> getAll()
        {
            try
            {
                _logging.Log("getting all QuickLink", "");
                return Ok(_quickLink.GetAllItem());
            }
            catch (Exception ex)
            {
                _logging.Log("getting all QuickLink failed", "error");
                return StatusCode(400,ex.Message);
            }
        }

        //Delete by id
        [HttpGet("{id:int}")]
        public async Task <IActionResult> getById(int id)
        {
            if (id <= 0)
            {
                _logging.Log("getting Announcement failed with ID - " + id, "warning");
                return BadRequest();
            }
            
            try
            {
                QuickLinkDto quickLinkDto = await _quickLink.GetByIdAsync(id);
                if(quickLinkDto != null) {
                    _logging.Log("getting QuickLink with ID - " + id, " ");
                    return Ok(_quickLink.GetByIdAsync(id));
                }
                _logging.Log("getting QuickLink failed with ID - " + id, " ");
                return BadRequest();
            }
            catch (Exception ex)
            {
                _logging.Log("getting QuickLink failed with ID - " + id, "warning");
                return StatusCode(400, ex.Message);
            }
        }
        //Delete by id
        [HttpDelete("{id:int}")]
        public async Task <IActionResult> DeleteById(int id)
        {
            try
            {
                bool isDeleted = await _quickLink.DeleteAsync(id);
                if (isDeleted)
                {
                    _logging.Log("Delete QuickLink successfully with ID - " + id, " ");
                    return Ok();
                }
                _logging.Log("Delete QuickLink failed with ID - " + id, " ");
                return BadRequest();
            }
            catch (Exception ex)
            {
                _logging.Log("Delete Announcement failed with ID - " + id, "error");
                return StatusCode(400, ex.Message);
            }
        }

        //Update by id
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateById(int id, [FromForm] QuickLinkDtoFile file)
        {
            try
            {
                QuickLinkDto dto  = await _quickLink.UpdateAsync(id, file);
                if (dto != null)
                {
                    _logging.Log("Update QuickLink successfully with ID - " + id, " ");
                    return Ok(dto);
                }
                _logging.Log("Update QuickLink failed with ID - " + id, " ");
                return BadRequest();
            }
            catch (Exception ex)
            {
                _logging.Log("Update QuickLink failed with ID - " + id, "error");
                return StatusCode(400, ex.Message);
            }

        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] QuickLinkDtoFile file)
        {
            try
            {
                _logging.Log("Create QuickLink successfully ", " ");
                return Ok(await _quickLink.CreateAsync(file));
            }
            catch (Exception ex)
            {
                _logging.Log("Create QuickLink failed ", "error");
                return StatusCode(400, ex.Message);
            }
        }

        //Get Count
        [HttpGet("getTotalPage")]
        public async Task<IActionResult> GetCountNews()
        {
            var count = _quickLink.GetCount();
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
                var allQuickLink = await _quickLink.GetAllItem();
                List<QuickLinks> items = _mapper.Map<List<QuickLinks>>(allQuickLink);
                var result = PagedList<QuickLinks>.Create(items, pageIndex, PAGE_SIZE);
                _logging.Log("getting QuickLinks with pageIndex - " + pageIndex, "");
                return Ok(result);

            }
            catch (Exception ex)
            {
                _logging.Log("getting QuickLinks error with pageIndex - " + pageIndex, "error");
                return StatusCode(400, ex.Message);
            }
        }

    }
}
