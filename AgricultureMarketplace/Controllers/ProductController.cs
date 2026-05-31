using AgricultureMarketplace.Application.DTOs.Product;
using AgricultureMarketplace.Domain.Entities;
using AgricultureMarketplace.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AgricultureMarketplace.Infrastructure.Services;

namespace AgricultureMarketplace.API.Controllers;

[ApiController]
[Route("api/products")]
public class ProductController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProductController(AppDbContext context)
    {
        _context = context;
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(CreateProductDto dto)
    {
        var product = new Product
        {
            Name = dto.Name,
            ProductionDate = dto.ProductionDate,
            ExpiryDate = dto.ExpiryDate,
            PiecesCount = dto.PiecesCount,
            CartonsCount = dto.CartonsCount,
            PiecesPerCarton = dto.PiecesPerCarton,
            Composition = dto.Composition,
            Type = dto.Type,
            Manufacturer = dto.Manufacturer,
            Description = dto.Description,
            UsageInstructions = dto.UsageInstructions
        };

        foreach (var url in dto.Images)
        {
            product.Images.Add(new ProductImage
            {
                Url = url
            });
        }

        await _context.Products.AddAsync(product);
        await _context.SaveChangesAsync();

        return Ok(product);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var products = await _context.Products
            .Include(x => x.Images)
            .ToListAsync();

        return Ok(products);
    }

    //--------------------------------------------------------------------

    [Authorize]
    [HttpPost("upload-images")]
    public async Task<IActionResult> UploadImages(
        [FromServices] FileService fileService,
        [FromForm] UploadProductImagesDto dto)
    {
        var urls = await fileService.UploadImages(dto.Images);

        return Ok(urls);
    }

}