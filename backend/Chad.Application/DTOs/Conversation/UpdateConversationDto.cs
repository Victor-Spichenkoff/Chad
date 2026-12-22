namespace Chad.Application.DTOs.Conversation;

public class UpdateConversationDto
{
    public string Label { get; set; }
    public Guid CurrentModelId { get; set; }
    public Guid? CurrentLeafId { get; set; }
}
