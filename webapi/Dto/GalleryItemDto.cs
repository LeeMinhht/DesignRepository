namespace webapi.Dto
{
    public class GalleryItemDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Image { get; set; }
        public int DocumentGalleryId { get; set; }
        public virtual DocumentGalleryDto? DocumentGallery { get; set; }
    }
}
