namespace GLMS.Web.Services
{
    public class FileService
    {
        public async Task<string> SaveFile(IFormFile file)
        {
            if (file == null || !file.FileName.EndsWith(".pdf"))
                throw new Exception("Only PDF files allowed");

            var fileName = Guid.NewGuid() + ".pdf";
            var path = Path.Combine("wwwroot/files", fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return "/files/" + fileName;
        }
        public bool IsValidPdf(string fileName)
        {
            return Path.GetExtension(fileName).ToLower() == ".pdf";
        }
    }
}
