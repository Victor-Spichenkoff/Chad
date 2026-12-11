namespace Chad.Domain.Entities;

public class Message: BaseEntity
{
    public string Content { get; private set; } = null!;
    public string Role { get; private set; } = null!;
    public string? PromptTokens { get; private set; }
    public string? CompletionTokens { get; private set; }
    public MessageStatus Status { get; private set; } = MessageStatus.Ok;

    public Guid ConversationId { get; private set; }
    public virtual Conversation Conversation { get; private set; } = null!;

    public Guid UsedModelId { get; private set; }
    public virtual Model UsedModel { get; private set; } = null!;

    public Guid? ParentId { get; private set; }
    public virtual Message? Parent { get; private set; }


    public Message() { }

    public Message(string content, string role, string promptTokens, string completionTokens,  Guid conversationId, Guid usedModelId, Guid? parentId, MessageStatus? status)
    {
        Content = content;
        Role = role;
        PromptTokens = promptTokens;
        CompletionTokens = completionTokens;
        ConversationId = conversationId;
        ParentId = parentId;
        if(status != null)
            Status = (MessageStatus)status;
        UsedModelId = usedModelId;
    }
}

public enum MessageStatus
{
    Ok = 1,
    Error = 2,
}
