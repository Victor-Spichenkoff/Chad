using Chad.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Chad.Infrastructure.Extensions.Repositories;

public static class MessageRepository
{
    public static async Task<Message?> GetLastMessage(this DbSet<Message> set, Guid conversationId, CancellationToken ct = default)
        => await set
            .OrderByDescending(e => e.CreatedAt)
            .FirstOrDefaultAsync(e =>
                e.ConversationId == conversationId
                && !e.IsDeleted
                , ct);
}
