using Chad.Domain.Entities;

namespace Chad.Application.DTOs.Message;

public class UpdateMessageRequest
{
    public required string Content { get; set; }
    public Guid? ParentId { get; set; }
    public int? PromptTokens { get; set; } = null;
    public int? CompletionsToken { get; set; } = null;
}

public class MessageResponse
{
    public Guid Id { get; private set; }
    public Guid ConversationId { get; private set; }
    public string Content { get; private set; } = null!;
    public string Role { get; private set; } = null!;
    public int? PromptTokens { get; private set; }
    public int? CompletionTokens { get; private set; }
    public MessageStatus Status { get; private set; } = MessageStatus.Ok;

    public Guid? UsedModelId { get; private set; }
    public Guid? ParentId { get; private set; }
}
