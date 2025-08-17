namespace webapi.Dto.DtoFile
{
    public class AnnouncementDtoFile
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public IFormFile Image { get; set; }
        public DateTime CreateDate { get; set; }
        public string Resource { get; set; }
    }
}
