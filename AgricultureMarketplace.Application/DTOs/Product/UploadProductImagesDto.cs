using Microsoft.AspNetCore.Http;

namespace AgricultureMarketplace.Application.DTOs.Product;

public class UploadProductImagesDto
{
    public List<IFormFile> Images { get; set; } = new();
}