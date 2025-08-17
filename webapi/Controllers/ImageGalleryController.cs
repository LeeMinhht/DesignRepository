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
    [Route("api/ImageGallery")]
    [ApiController]
    public class ImageGalleryController : ControllerBase
    {
        private readonly IImageGalleryService _imageGallery;
        private readonly ILogging _logging;
        private IMapper _mapper;
        public static int PAGE_SIZE { get; set; } = 3;
        public ImageGalleryController(IImageGalleryService imageGallery, ILogging logging, IMapper mapper) 
        {
            _imageGallery = imageGallery;
            _logging = logging;
            _mapper = mapper;
        }
        //Get All
        [HttpGet]
        public async Task <IActionResult> getAll()
        {
            try
            {
                _logging.Log("getting all ImageGallery", "");
                return Ok(_imageGallery.GetAllItem());
            }
            catch (Exception ex)
            {
                _logging.Log("getting all ImageGallery failed", "error");
                return StatusCode(400,ex.Message);
            }
        }

        //Delete by id
        [HttpGet("{id:int}")]
        public async Task <IActionResult> getById(int id)
        {
            if (id <= 0)
            {
                _logging.Log("getting ImageGallery failed with ID - " + id, "warning");
                return BadRequest();
            }
            
            try
            {
                ImageGalleryDto imageGallerydto = await _imageGallery.GetByIdAsync(id);
                if(imageGallerydto != null) {
                    _logging.Log("getting ImageGallery with ID - " + id, " ");
                    return Ok(_imageGallery.GetByIdAsync(id));
                }
                _logging.Log("getting ImageGallery failed with ID - " + id, " ");
                return BadRequest();
            }
            catch (Exception ex)
            {
                _logging.Log("getting ImageGallery failed with ID - " + id, "warning");
                return StatusCode(400, ex.Message);
            }
        }
        //Delete by id
        [HttpDelete("{id:int}")]
        public async Task <IActionResult> DeleteById(int id)
        {
            try
            {
                bool isDeleted = await _imageGallery.DeleteAsync(id);
                if (isDeleted)
                {
                    _logging.Log("Delete ImageGallery successfully with ID - " + id, " ");
                    return Ok();
                }
                _logging.Log("getting ImageGallery failed with ID - " + id, " ");
                return BadRequest();
            }
            catch (Exception ex)
            {
                _logging.Log("Delete ImageGallery failed with ID - " + id, "error");
                return StatusCode(400, ex.Message);
            }
        }

        //Update by id
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateById(int id, [FromForm] ImageGalleryDtoFile imageGalleryDtoFile)
        {
            try
            {
                ImageGalleryDto dto  = await _imageGallery.UpdateAsync(id, imageGalleryDtoFile);
                if (dto != null)
                {
                    _logging.Log("Update ImageGallery successfully with ID - " + id, " ");
                    return Ok(dto);
                }
                _logging.Log("Update ImageGallery failed with ID - " + id, " ");
                return BadRequest();
            }
            catch (Exception ex)
            {
                _logging.Log("Update ImageGallery failed with ID - " + id, "error");
                return StatusCode(400, ex.Message);
            }

        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] ImageGalleryDtoFile file)
        {
            try
            {
                _logging.Log("Create ImageGallery successfully ", " ");
                return Ok(await _imageGallery.CreateAsync(file));
            }
            catch (Exception ex)
            {
                _logging.Log("Create ImageGallery failed ", "error");
                return StatusCode(400, ex.Message);
            }
        }

        [HttpGet("getTotalPage")]
        public async Task<IActionResult> GetCountNews()
        {
            var count = _imageGallery.GetCount();
            var totalPage = count / PAGE_SIZE;
            if (count % PAGE_SIZE != 0)
            {
                totalPage += 1;
            }
            _logging.Log("Getting total page", " ");
            return Ok(totalPage);
        }

        [HttpGet("pagging/{pageIndex:int}")]
        public async Task<IActionResult> Paging(int pageIndex)
        {
            try
            {
                var allImage = await _imageGallery.GetAllItem();
                List<ImageGallery> items = _mapper.Map<List<ImageGallery>>(allImage);
                var result = PagedList<ImageGallery>.Create(items, pageIndex, PAGE_SIZE);
                _logging.Log("getting ImageGallery with pageIndex - " + pageIndex, "");
                return Ok(result);

            }
            catch (Exception ex)
            {
                _logging.Log("getting ImageGallery error with pageIndex - " + pageIndex, "error");
                return StatusCode(400, ex.Message);
            }
        }

    }
}
