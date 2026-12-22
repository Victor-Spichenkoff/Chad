namespace Chad.Application.DTOs.Conversation;

public record ConversationResponse
{
    public Guid Id { get; set; }
    public string Label { get; set; }
    public Guid ProfileId { get; set; }
    public Guid CurrentModelId { get; set; }
    public Guid? CurrentLeafId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
