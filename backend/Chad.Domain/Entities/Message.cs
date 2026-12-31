namespace Chad.Domain.Entities;

public class Message: BaseEntity
{
    public string Content { get; private set; } = null!;
    public string Role { get; private set; } = null!;
    public int? PromptTokens { get; private set; }
    public int? CompletionTokens { get; private set; }
    public MessageStatus Status { get; private set; } = MessageStatus.Ok;

    public Guid ConversationId { get; private set; }
    public virtual Conversation Conversation { get; private set; } = null!;

    public Guid? UsedModelId { get; private set; }
    public virtual Model? UsedModel { get; private set; } = null!;

    public Guid? ParentId { get; private set; }
    public virtual Message? Parent { get; private set; }


    public Message() { }

    public Message(string content, string role, Guid conversationId, Guid? parentId = null, MessageStatus status = MessageStatus.Ok, Guid? usedModelId = null,  int promptTokens=0, int completionTokens=0)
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

    public void UpdateMessage(string newContent)
    {
        Content = newContent;
    }

    public void UpdateStatus(MessageStatus newStatus)
    {
        Status = newStatus;
    }

    public void Update(string newContent, Guid? parenteId = null, int? promptTokens = null, int? completionTokens = null)
    {
        Content = newContent;
        ParentId =  parenteId;
        PromptTokens = promptTokens;
        CompletionTokens = completionTokens;
    }
}

public enum MessageStatus
{
    Ok = 1,
    Error = 2,
    Canceled = 3,
    Streaming = 4
}
