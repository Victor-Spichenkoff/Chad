using Asp.Versioning;
using Chad.Application.DTOs.Conversation;
using Chad.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Chad.API.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("[controller]")]
public class ConversationController : ChadController
{
    private readonly IConversationService _conversationService;

    public ConversationController(IConversationService conversationService)
    {
        _conversationService = conversationService;
    }

    [HttpGet("{conversationId}")]
    [ProducesResponseType(typeof(ConversationResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get(Guid conversationId)
    {
        return Ok(await _conversationService.GetConversation(conversationId));
    }

    [HttpGet()]
    [ProducesResponseType(typeof(IList<ConversationResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get([FromQuery] int page = 0, [FromQuery] int take = 10, [FromQuery] Guid? profileId = null)
    {
        return Ok(await _conversationService.GetConversations(page, take, profileId));
    }

    [HttpPost("")]
    [ProducesResponseType(typeof(ConversationResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create([FromBody] CreateConversationDto conversation)
    {
        if(ProfileId == null)
            return NotFound("Profile not found");
        return Ok(await _conversationService.CreateConversation((Guid)ProfileId, conversation));
    }

    [HttpPut("{conversationId}")]
    [ProducesResponseType(typeof(ConversationResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(Guid conversationId, [FromBody] UpdateConversationDto conversation)
    {
        return Ok(await _conversationService.UpdateConversation(conversationId, conversation));
    }

    [HttpDelete("{conversationId}")]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete(Guid conversationId)
    {
        return Ok(await _conversationService.DeleteConversation(conversationId));
    }
}
