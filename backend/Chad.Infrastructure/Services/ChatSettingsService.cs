using Chad.Domain.Objects;

namespace Chad.Infrastructure.Services;

public static class ChatSettingsService
{
    static MessageItem GetConversationSystemNote(Guid conversationId)
    {
        return new MessageItem()
        {
            Role = MessageRole.System,
            Message = "Responda como assistente útil. Respostas por volta de 1000 caracteres no máximo."
        };
    }
}
