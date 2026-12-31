using Asp.Versioning;
using Chad.Application.DTOs.Message;
using Chad.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Chad.API.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("[controller]")]
public class MessageController : ChadController
{
    private readonly IMessageService _messageService;

    public MessageController(IMessageService messageService)
    {
        _messageService = messageService;
    }

    [HttpGet("conversation/{conversationId}")]
    [ProducesResponseType(typeof(IList<MessageResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByConversation(Guid conversationId, [FromQuery] int page = 0, [FromQuery] int take = 10)
    {
        return Ok(await _messageService.GetMessagesByConversation(conversationId, page, take));
    }

    [HttpPut("{messageId}")]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(Guid messageId, [FromBody] UpdateMessageRequest message)
    {
        return Ok(await _messageService.UpdateMessage(messageId, message));
    }

    [HttpDelete("{messageId}")]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete(Guid messageId)
    {
        return Ok(await _messageService.DeleteMessage(messageId));
    }
}
