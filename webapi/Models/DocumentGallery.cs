namespace webapi.Models
{
    public class DocumentGallery
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public virtual List<GalleryItem>? GalleryItems { get; set; }

    }
}
