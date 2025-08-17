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
    [Route("api/announcement")]
    [ApiController]
    public class AnnouncementController : ControllerBase
    {
        private readonly IAnnouncementService _announcement;
        private readonly ILogging _logging;
        private IMapper _mapper;
        public static int PAGE_SIZE { get; set; } = 3;
        public AnnouncementController(IAnnouncementService announcement, ILogging logging, IMapper mapper)
        {
            _announcement = announcement;
            _logging = logging;
            _mapper = mapper;
        }
        //Get All
        [HttpGet]
        public async Task <IActionResult> getAll()
        {
            try
            {
                _logging.Log("getting all Announcement", "");
                return Ok(_announcement.GetAllItem());
            }
            catch (Exception ex)
            {
                _logging.Log("getting all Announcement failed", "error");
                return StatusCode(400,ex.Message);
            }
        }

        //Delete by id
        [HttpGet("{id}")]
        public async Task <IActionResult> getById(int id)
        {
            try
            {
                AnnouncementDto announcementDto = await _announcement.GetByIdAsync(id);
                if(announcementDto != null) {
                    _logging.Log("getting Announcement with ID - " + id, " ");
                    return Ok(_announcement.GetByIdAsync(id));
                }
                /*_logging.Log("getting Announcement failed with ID - " + id, " ");
                return BadRequest();*/
                throw new Exception();
            }
            catch (Exception ex)
            {
                _logging.Log(ex.ToString(), "error");
                return StatusCode(400, ex.Message);
            }
        }
        //Delete by id
        [HttpDelete("{id}")]
        public async Task <IActionResult> DeleteById(int id)
        {
            try
            {
                bool isDeleted = await _announcement.DeleteAsync(id);
                if (isDeleted)
                {
                    _logging.Log("Delete Announcement successfully with ID - " + id, " ");
                    return Ok();
                }
                _logging.Log("Delete Announcement failed with ID - " + id, " ");
                return BadRequest();
            }
            catch (Exception ex)
            {
                _logging.Log(ex.ToString(), "error");
                return StatusCode(400, ex.Message);
            }
        }

        //Update by id
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateById(int id, [FromForm] AnnouncementDtoFile announcementDtoFile)
        {
            try
            {
                AnnouncementDto dto  = await _announcement.UpdateAsync(id, announcementDtoFile);
                if (dto != null)
                {
                    _logging.Log("Update Announcement successfully with ID - " + id, " ");
                    return Ok(dto);
                }
                _logging.Log("Update Announcement failed with ID - " + id, " ");
                return BadRequest();
            }
            catch (Exception ex)
            {
                _logging.Log("Update Announcement failed with ID - " + id, "error");
                return StatusCode(400, ex.Message);
            }

        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] AnnouncementDtoFile file)
        {
            try
            {
                _logging.Log("Create Announcement successfully ", " ");
                return Ok(await _announcement.CreateAsync(file));
            }
            catch (Exception ex)
            {
                _logging.Log("Create Announcement failed ", "error");
                return StatusCode(400, ex.Message);
            }
        }

        //Get Count
        [HttpGet("getTotalPage")]
        public async Task<IActionResult> GetCountNews()
        {
            var count = _announcement.GetCount();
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
                var allAnnoucement = await _announcement.GetAllItem();
                List<Announcement> items = _mapper.Map<List<Announcement>>(allAnnoucement);
                var result = PagedList<Announcement>.Create(items, pageIndex, PAGE_SIZE);
                _logging.Log("getting Announcement with pageIndex - " + pageIndex, "");
                return Ok(result);

            }
            catch (Exception ex)
            {
                _logging.Log("getting Announcement error with pageIndex - " + pageIndex, "error");
                return StatusCode(400, ex.Message);
            }
        }

    }
}
