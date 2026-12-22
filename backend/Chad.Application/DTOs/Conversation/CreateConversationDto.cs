namespace Chad.Application.DTOs.Conversation;

public class CreateConversationDto
{
    public string Label { get; set; }
    public Guid? CurrentModelId { get; set; }
}
