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
    [Route("api/documentGallery")]
    [ApiController]
    public class DocumentGalleryController : ControllerBase
    {
        private readonly IDocumentGalleryService _documentGallery;
        private readonly ILogger<DocumentGalleryController> _logger;

        public static int PAGE_SIZE { get; set; } = 3;
        public DocumentGalleryController(IDocumentGalleryService documentGallery,ILogger<DocumentGalleryController> logger )
        {
            _documentGallery = documentGallery;
            _logger = logger;
        }
        //Get All
        [HttpGet]
        public async Task <IActionResult> getAll()
        {
            try
            {
                
                return Ok(_documentGallery.GetAllItem());
            }
            catch (Exception ex)
            {
                
                return StatusCode(400,ex.Message);
            }
        }

        //Delete by id
        [HttpGet("{id:int}")]

        public async Task <IActionResult> getById(int id)
        {
            
            try
            {
                DocumentGalleryDto dto = await _documentGallery.GetByIdAsync(id);
                if(dto != null) {

                    _logger.LogInformation("Getting DocumentGallery by Id",dto);
                    return Ok(_documentGallery.GetByIdAsync(id));
                }
                /*_logging.Log("Can not found DocumentGallery with ID - " + id, "warning");*/
                int.Parse("asd");
                throw new Exception();
                
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode(400, ex.Message);
            }
        }
        //Delete by id
        [HttpDelete("{id:int}")]
        public async Task <IActionResult> DeleteById(int id)
        {
            try
            {
                bool isDeleted = await _documentGallery.DeleteAsync(id);
                if (isDeleted)
                {
                    
                    return Ok();
                }
                
                return BadRequest();
            }
            catch (Exception ex)
            {
                
                return StatusCode(400, ex.Message);
            }
        }

        //Update by id
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateById(int id, [FromForm] DocumentGalletyDtoFile file)
        {
            try
            {
                DocumentGalleryDto dto  = await _documentGallery.UpdateAsync(id, file);
                if (dto != null)
                {
                    
                    return Ok(dto);
                }
                
                return BadRequest();
            }
            catch (Exception ex)
            {
                
                return StatusCode(400, ex.Message);
            }

        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] DocumentGalletyDtoFile file)
        {
            try
            {
                
                return Ok(await _documentGallery.CreateAsync(file));
            }
            catch (Exception ex)
            {
                
                return StatusCode(400, ex.Message);
            }
        }

        //Get Count
        [HttpGet("getTotalPage")]
        public async Task<IActionResult> GetCountNews()
        {
            var count = _documentGallery.GetCount();
            var totalPage = count / PAGE_SIZE;
            if (count % PAGE_SIZE != 0)
            {
                totalPage += 1;
            }
            
            return Ok(totalPage);
        }

    }
}
