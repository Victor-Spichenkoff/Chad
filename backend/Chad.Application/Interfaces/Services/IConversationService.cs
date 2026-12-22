using Chad.Application.DTOs.Conversation;

namespace Chad.Application.Interfaces.Services;

public interface IConversationService : IScopedService
{
    public Task<ConversationResponse> GetConversation(Guid conversationId);

    // Paged in 10
    public Task<IList<ConversationResponse>> GetConversations(int page, int take = 10, Guid? profileId = null);

    public Task<ConversationResponse> CreateConversation(Guid profileId, CreateConversationDto conversation);

    public Task<ConversationResponse> UpdateConversation(Guid conversationId, UpdateConversationDto conversation);

    public Task<bool> DeleteConversation(Guid conversationId);
}
