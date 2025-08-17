namespace webapi.Utills
{
    public static class UploadFile
    {
        public static string SaveFilePathToFolder(this IFormFile file)
        {
            string relativeFilePath = Path.Combine("Upload", Guid.NewGuid().ToString() + Path.GetExtension(file.FileName));

            // Tạo đường dẫn tuyệt đối cho tập tin lưu trữ
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), relativeFilePath);

            // Mở một luồng tập tin để lưu dữ liệu
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                // Sao chép dữ liệu từ tập tin gốc (IFormFile) vào tập tin lưu trữ
                file.CopyTo(fileStream);
            }
            // Trả về đường dẫn tương đối của tập tin đã lưu
            return relativeFilePath;
        }
    }
}
