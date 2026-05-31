namespace AgricultureMarketplace.Application.DTOs.Product;

public class CreateProductDto
{
    public string Name { get; set; } = string.Empty;

    public DateTime ProductionDate { get; set; }

    public DateTime ExpiryDate { get; set; }

    public int PiecesCount { get; set; }

    public int CartonsCount { get; set; }

    public int PiecesPerCarton { get; set; }

    public string Composition { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;

    public string Manufacturer { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string? UsageInstructions { get; set; }

    public List<string> Images { get; set; } = new();
}