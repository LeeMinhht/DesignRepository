namespace webapi.Dto.DtoFile
{
    public class GalleryItemDtoFile
    {
        public string Title { get; set; }
        public IFormFile Image { get; set; }
        public int DocumentGalleryId { get; set; }
    }
}
