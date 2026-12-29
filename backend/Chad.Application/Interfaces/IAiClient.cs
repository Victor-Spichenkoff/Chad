using Chad.Domain.Entities;
using Chad.Domain.Objects;

namespace Chad.Application.Interfaces;

public interface IAiClient
{
    IAsyncEnumerable<string> StreamAsync(IEnumerable<MessageItem> history, CancellationToken ct);
}
