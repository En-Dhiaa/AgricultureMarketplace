using AgricultureMarketplace.Application.Interfaces;
using AgricultureMarketplace.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgricultureMarketplace.API.Controllers;

[ApiController]
[Route("api/webhooks/meta")]
public class MetaWebhookController : ControllerBase
{
    private readonly AppDbContext _context;

    public MetaWebhookController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> Receive([FromBody] dynamic payload)
    {
        // لاحقًا نحولها DTO رسمي

        string source = "whatsapp"; // نحددها من payload
        string externalUserId = "123";
        string messageText = "hello";

        var conversation = await _context.Conversations
            .FirstOrDefaultAsync(x =>
                x.ExternalUserId == externalUserId &&
                x.Source == source);

        if (conversation == null)
        {
            conversation = new Conversation
            {
                ExternalUserId = externalUserId,
                Source = source
            };

            _context.Conversations.Add(conversation);
            await _context.SaveChangesAsync();
        }

        var message = new Message
        {
            ConversationId = conversation.Id,
            Content = messageText,
            IsFromUser = true
        };

        _context.Messages.Add(message);
        await _context.SaveChangesAsync();

        return Ok();
    }



//--------------------------------------------------------------------- send message

[HttpPost("reply")]
    public async Task<IActionResult> Reply(Guid conversationId, string message)
    {
        var conversation = await _context.Conversations
            .FirstOrDefaultAsync(x => x.Id == conversationId);

        if (conversation == null)
            return NotFound();

        var msg = new Message
        {
            ConversationId = conversationId,
            Content = message,
            IsFromUser = false
        };

        _context.Messages.Add(msg);
        await _context.SaveChangesAsync();

        // هنا تربطه لاحقًا بـ Meta API إرسال فعلي

        return Ok();
    }


}