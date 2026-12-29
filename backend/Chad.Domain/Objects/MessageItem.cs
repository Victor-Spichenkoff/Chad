namespace Chad.Domain.Objects;

public class MessageItem
{
    public MessageRole Role { get; set; }
    public string Message { get; set; }
}

public enum MessageRole
{
    System,
    User,
    Assistant,
}
