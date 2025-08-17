namespace webapi.Dto
{
    public class DocumentGalleryDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public virtual List<GalleryItemDto>? GalleryItems { get; set; }

    }
}
