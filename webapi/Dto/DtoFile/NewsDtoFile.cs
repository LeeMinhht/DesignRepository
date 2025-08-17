namespace webapi.Dto.DtoFile
{
    public class NewsDtoFile
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public IFormFile Image { get; set; }
        public DateTime CreateDate { get; set; }
    }
}
