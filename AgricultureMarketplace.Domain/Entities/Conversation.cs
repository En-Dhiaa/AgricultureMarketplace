using AgricultureMarketplace.Domain.Common;

public class Conversation : BaseEntity
{
    public string ExternalUserId { get; set; } = string.Empty; // رقم واتس أو IG ID

    public string Source { get; set; } = string.Empty;
    // whatsapp | instagram | messenger | app

    public string? UserName { get; set; }

    public List<Message> Messages { get; set; } = new();
}