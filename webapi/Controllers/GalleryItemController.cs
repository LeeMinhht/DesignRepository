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
    [Route("api/galleryItem")]
    [ApiController]
    public class GalleryItemController : ControllerBase
    {
        private readonly IGalleryItemService _galleryItem;
        private readonly ILogging _logging;
        public static int PAGE_SIZE { get; set; } = 3;
        public GalleryItemController(IGalleryItemService galleryItem, ILogging logging)
        {
            _galleryItem = galleryItem;
            _logging = logging;
        }
        //Get All
        [HttpGet]
        public async Task <IActionResult> getAll()
        {
            try
            {
                _logging.Log("getting all GalleryItem", "");
                return Ok(_galleryItem.GetAllItem());
            }
            catch (Exception ex)
            {
                _logging.Log("getting all GalleryItem failed", "error");
                return StatusCode(400,ex.Message);
            }
        }

        //Delete by id
        [HttpGet("{id:int}")]
        public async Task <IActionResult> getById(int id)
        {
            if (id <= 0)
            {
                _logging.Log("getting GalleryItem failed with ID - " + id, "warning");
                return BadRequest();
            }
            
            try
            {
                GalleryItemDto dto = await _galleryItem.GetByIdAsync(id);
                if(dto != null) {
                    _logging.Log("getting GalleryItem with ID - " + id, " ");
                    return Ok(_galleryItem.GetByIdAsync(id));
                }
                _logging.Log("getting GalleryItem failed with ID - " + id, " ");
                return BadRequest();
            }
            catch (Exception ex)
            {
                _logging.Log("getting GalleryItem failed with ID - " + id, "warning");
                return StatusCode(400, ex.Message);
            }
        }
        //Delete by id
        [HttpDelete("{id:int}")]
        public async Task <IActionResult> DeleteById(int id)
        {
            try
            {
                bool isDeleted = await _galleryItem.DeleteAsync(id);
                if (isDeleted)
                {
                    _logging.Log("Delete GalleryItem successfully with ID - " + id, " ");
                    return Ok();
                }
                _logging.Log("getting GalleryItem failed with ID - " + id, " ");
                return BadRequest();
            }
            catch (Exception ex)
            {
                _logging.Log("Delete GalleryItem failed with ID - " + id, "error");
                return StatusCode(400, ex.Message);
            }
        }

        //Update by id
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateById(int id, [FromForm] GalleryItemDtoFile file)
        {
            try
            {
                GalleryItemDto dto  = await _galleryItem.UpdateAsync(id, file);
                if (dto != null)
                {
                    _logging.Log("Update GalleryItem successfully with ID - " + id, " ");
                    return Ok(dto);
                }
                _logging.Log("Update GalleryItem failed with ID - " + id, " ");
                return BadRequest();
            }
            catch (Exception ex)
            {
                _logging.Log("Update GalleryItem failed with ID - " + id, "error");
                return StatusCode(400, ex.Message);
            }

        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] GalleryItemDtoFile file)
        {
            try
            {
                _logging.Log("Create GalleryItem successfully ", " ");
                return Ok(await _galleryItem.CreateAsync(file));
            }
            catch (Exception ex)
            {
                _logging.Log("Create GalleryItem failed ", "error");
                return StatusCode(400, ex.Message);
            }
        }

        //Get Count
        [HttpGet("getTotalPage")]
        public async Task<IActionResult> GetCountNews()
        {
            var count = _galleryItem.GetCount();
            var totalPage = count / PAGE_SIZE;
            if (count % PAGE_SIZE != 0)
            {
                totalPage += 1;
            }
            _logging.Log("Getting total page", " ");
            return Ok(totalPage);
        }

    }
}
