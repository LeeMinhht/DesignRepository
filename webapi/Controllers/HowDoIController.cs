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
    [Route("api/howDoI")]
    [ApiController]
    public class HowDoIController : ControllerBase
    {
        private readonly IHowDoIService _howDoI;
        private readonly ILogging _logging;
        private IMapper _mapper;
        public static int PAGE_SIZE { get; set; } = 3;
        public HowDoIController(IHowDoIService howdoI, ILogging logging, IMapper mapper)
        {
            _howDoI = howdoI;
            _logging = logging;
            _mapper = mapper;
        }
        //Get All
        [HttpGet]
        public async Task<IActionResult> getAll()
        {
            try
            {
                _logging.Log("getting all HowDoI", "");
                return Ok(_howDoI.GetAllItem());
            }
            catch (Exception ex)
            {
                _logging.Log("getting all HowDoI failed", "error");
                return StatusCode(400, ex.Message);
            }
        }

        //Delete by id
        [HttpGet("{id:int}")]
        public async Task<IActionResult> getById(int id)
        {
            if (id <= 0)
            {
                _logging.Log("getting HowDoI failed with ID - " + id, "warning");
                return BadRequest();
            }

            try
            {
                HowDoIDto howDoIDto = await _howDoI.GetByIdAsync(id);
                if (howDoIDto != null)
                {
                    _logging.Log("getting HowDoI with ID - " + id, " ");
                    return Ok(_howDoI.GetByIdAsync(id));
                }
                _logging.Log("getting HowDoI failed with ID - " + id, " ");
                return BadRequest();
            }
            catch (Exception ex)
            {
                _logging.Log("getting HowDoI failed with ID - " + id, "warning");
                return StatusCode(400, ex.Message);
            }
        }
        //Delete by id
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteById(int id)
        {
            try
            {
                bool isDeleted = await _howDoI.DeleteAsync(id);
                if (isDeleted)
                {
                    _logging.Log("Delete HowDoI successfully with ID - " + id, " ");
                    return Ok();
                }
                _logging.Log("getting HowDoI failed with ID - " + id, " ");
                return BadRequest();
            }
            catch (Exception ex)
            {
                _logging.Log("Delete HowDoI failed with ID - " + id, "error");
                return StatusCode(400, ex.Message);
            }
        }

        //Update by id
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateById(int id, [FromForm] HowDoIDtoFile howDoIDtoFile)
        {
            try
            {
                HowDoIDto dto = await _howDoI.UpdateAsync(id, howDoIDtoFile);
                if (dto != null)
                {
                    _logging.Log("Update HowDoI successfully with ID - " + id, " ");
                    return Ok(dto);
                }
                _logging.Log("Update HowDoI failed with ID - " + id, " ");
                return BadRequest();
            }
            catch (Exception ex)
            {
                _logging.Log("Update HowDoI failed with ID - " + id, "error");
                return StatusCode(400, ex.Message);
            }

        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] HowDoIDtoFile file)
        {
            try
            {
                _logging.Log("Create HowDoI successfully ", " ");
                return Ok(await _howDoI.CreateAsync(file));
            }
            catch (Exception ex)
            {
                _logging.Log("Create HowDoI failed ", "error");
                return StatusCode(400, ex.Message);
            }
        }

        //Get Count
        [HttpGet("getTotalPage")]
        public async Task<IActionResult> GetCountNews()
        {
            var count = _howDoI.GetCount();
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
                var allNews = await _howDoI.GetAllItem();
                List<HowDoI> items = _mapper.Map<List<HowDoI>>(allNews);
                var result = PagedList<HowDoI>.Create(items, pageIndex, PAGE_SIZE);
                _logging.Log("getting HowDoI with pageIndex - " + pageIndex, "");
                return Ok(result);

            }
            catch (Exception ex)
            {
                _logging.Log("getting HowDoI error with pageIndex - " + pageIndex, "error");
                return StatusCode(400, ex.Message);
            }

        }
    }
}
