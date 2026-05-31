namespace AgricultureMarketplace.Infrastructure.Services;

public class FileService
{
    private readonly IWebHostEnvironment _env;

    public FileService(IWebHostEnvironment env)
    {
        _env = env;
    }

    public async Task<List<string>> UploadImages(List<IFormFile> files)
    {
        var urls = new List<string>();

        var uploadPath = Path.Combine(
            _env.WebRootPath,
            "uploads/products"
        );

        if (!Directory.Exists(uploadPath))
            Directory.CreateDirectory(uploadPath);

        foreach (var file in files)
        {
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";

            var fullPath = Path.Combine(uploadPath, fileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var url = $"/uploads/products/{fileName}";

            urls.Add(url);
        }

        return urls;
    }
}