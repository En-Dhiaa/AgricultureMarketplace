using AgricultureMarketplace.Domain.Common;

namespace AgricultureMarketplace.Domain.Entities;

public class Product : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public DateTime ProductionDate { get; set; }

    public DateTime ExpiryDate { get; set; }

    // Quantity Details
    public int PiecesCount { get; set; }

    public int CartonsCount { get; set; }

    public int PiecesPerCarton { get; set; }

    // Product Info
    public string Composition { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;

    public string Manufacturer { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string? UsageInstructions { get; set; }

    // Images (simple now, advanced later)
    public List<ProductImage> Images { get; set; } = new();
}