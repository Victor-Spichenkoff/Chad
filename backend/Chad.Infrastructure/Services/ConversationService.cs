using Chad.Application.DTOs.Conversation;
using Chad.Application.Interfaces.Services;
using Chad.Domain.Entities;
using Chad.Domain.Exceptions;
using Chad.Infrastructure.Extensions;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace Chad.Infrastructure.Services;

public class ConversationService : IConversationService
{
    private readonly ChadDbContext _context;

    public ConversationService(ChadDbContext context)
    {
        _context = context;
    }

    public async Task<ConversationResponse> GetConversation(Guid conversationId)
    {
        var conversation = await _context.Conversations.GetByIdAsync(conversationId);
        if (conversation == null)
            throw new NotFoundException("Conversation not found");

        return conversation.Adapt<ConversationResponse>();
    }

    public async Task<IList<ConversationResponse>> GetConversations(int page, int take = 10, Guid? profileId = null)
    {
        return await _context.Conversations
            .Where(c => !c.IsDeleted && (profileId == null || c.ProfileId == profileId))
            .OrderByDescending(c => c.CreatedAt)
            .Skip(page * take)
            .Take(take)
            .ProjectToType<ConversationResponse>()
            .ToListAsync();
    }

    public async Task<ConversationResponse> CreateConversation(Guid profileId, CreateConversationDto conversation)
    {
        var profile = await _context.Profiles.GetByIdAsync(profileId);
        if (profile == null)
            throw new NotFoundException("Profile not found");

        Guid modelId;
        Model? model;
        if (conversation.CurrentModelId != null)
        {
            model = await _context.Models.GetByIdAsync((Guid)conversation.CurrentModelId);
            if(model == null)
                throw new NotFoundException("Model not found");
            modelId = model.Id;
        }
        else// não tem no usuário, pega o de maior prioridade que achar
        {
            model = await _context.Models.OrderBy(m => m.Id).FirstOrDefaultAsync();
            if(model == null)
                throw new NotFoundException("There's no Model available to use");
            modelId = model.Id;
        }


        var createdConversation = new Conversation(
            conversation.Label,
            profile.Id,
            modelId);

        var created = await _context.CreateAsync(createdConversation);
        return created.Adapt<ConversationResponse>();
    }

    public async Task<ConversationResponse> UpdateConversation(Guid conversationId, UpdateConversationDto conversation)
    {
        var found = await _context.Conversations.GetByIdAsync(conversationId);
        if (found == null)
            throw new NotFoundException("Conversation not found");

        found.Update(
            conversation.Label,
            conversation.CurrentModelId,
            conversation.CurrentLeafId);

        var updated = await _context.UpdateAsync(found);
        return updated.Adapt<ConversationResponse>();
    }

    public async Task<bool> DeleteConversation(Guid conversationId)
    {
        var conversation = await _context.Conversations.GetByIdAsync(conversationId);
        if (conversation == null)
            throw new NotFoundException("Conversation not found");

        return await _context.SoftDeleteAsync(conversation);
    }
}
