using AgricultureMarketplace.Domain.Common;

public class Message : BaseEntity
{
    public Guid ConversationId { get; set; }

    public Conversation Conversation { get; set; } = null!;

    public string Content { get; set; } = string.Empty;

    public bool IsFromUser { get; set; }

    public DateTime SentAt { get; set; } = DateTime.UtcNow;
}