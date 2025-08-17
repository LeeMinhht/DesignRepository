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
    [Route("api/videoGallery")]
    [ApiController]
    public class VideoGalleryController : ControllerBase
    {
        private readonly IVideoGalleryService _videoGallery;
        private readonly ILogging _logging;
        private IMapper _mapper;
        public static int PAGE_SIZE { get; set; } = 3;
        public VideoGalleryController(IVideoGalleryService videoGallery, ILogging logging, IMapper mapper)
        {
            _videoGallery = videoGallery;
            _logging = logging;
            _mapper = mapper;
        }
        //Get All
        [HttpGet]
        public async Task <IActionResult> getAll()
        {
            try
            {
                _logging.Log("getting all VieoGallery", "");
                return Ok(_videoGallery.GetAllItem());
            }
            catch (Exception ex)
            {
                _logging.Log("getting all VieoGallery failed", "error");
                return StatusCode(400,ex.Message);
            }
        }

        //Delete by id
        [HttpGet("{id:int}")]
        public async Task <IActionResult> getById(int id)
        {
            if (id <= 0)
            {
                _logging.Log("getting VieoGallery failed with ID - " + id, "warning");
                return BadRequest();
            }
            
            try
            {
                VideoGalleryDto videoGalleryDto = await _videoGallery.GetByIdAsync(id);
                if(videoGalleryDto != null) {
                    _logging.Log("getting VieoGallery with ID - " + id, " ");
                    return Ok(_videoGallery.GetByIdAsync(id));
                }
                _logging.Log("getting VieoGallery failed with ID - " + id, " ");
                return BadRequest();
            }
            catch (Exception ex)
            {
                _logging.Log("getting VieoGallery failed with ID - " + id, "warning");
                return StatusCode(400, ex.Message);
            }
        }
        //Delete by id
        [HttpDelete("{id:int}")]
        public async Task <IActionResult> DeleteById(int id)
        {
            try
            {
                bool isDeleted = await _videoGallery.DeleteAsync(id);
                if (isDeleted)
                {
                    _logging.Log("Delete VieoGallery successfully with ID - " + id, " ");
                    return Ok();
                }
                _logging.Log("getting VieoGallery failed with ID - " + id, " ");
                return BadRequest();
            }
            catch (Exception ex)
            {
                _logging.Log("Delete VieoGallery failed with ID - " + id, "error");
                return StatusCode(400, ex.Message);
            }
        }

        //Update by id
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateById(int id, [FromForm] VideoDtoFile videoDtoFile)
        {
            try
            {
                VideoGalleryDto dto  = await _videoGallery.UpdateAsync(id, videoDtoFile);
                if (dto != null)
                {
                    _logging.Log("Update VieoGallery successfully with ID - " + id, " ");
                    return Ok(dto);
                }
                _logging.Log("Update VieoGallery failed with ID - " + id, " ");
                return BadRequest();
            }
            catch (Exception ex)
            {
                _logging.Log("Update VieoGallery failed with ID - " + id, "error");
                return StatusCode(400, ex.Message);
            }

        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] VideoDtoFile file)
        {
            try
            {
                _logging.Log("Create VieoGallery successfully ", " ");
                return Ok(await _videoGallery.CreateAsync(file));
            }
            catch (Exception ex)
            {
                _logging.Log("Create VieoGallery failed ", "error");
                return StatusCode(400, ex.Message);
            }
        }

        //Get Count
        [HttpGet("getTotalPage")]
        public async Task<IActionResult> GetCountNews()
        {
            var count = _videoGallery.GetCount();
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
                var allVideo = await _videoGallery.GetAllItem();
                List<VideoGallery> items = _mapper.Map<List<VideoGallery>>(allVideo);
                var result = PagedList<VideoGallery>.Create(items, pageIndex, PAGE_SIZE);
                _logging.Log("getting VideoGallerys with pageIndex - "+pageIndex, "");
                return Ok(result);

            }
            catch (Exception ex)
            {
                _logging.Log("getting VideoGallerys error with pageIndex - " + pageIndex, "error");
                return StatusCode(400, ex.Message);
            }
        }

    }
}
