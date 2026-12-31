using System.Runtime.CompilerServices;

namespace Chad.Application.Interfaces.Services;

public interface IMessageService: IScopedService
{
    public IAsyncEnumerable<string> SendAsync(
        Guid conversationId,  string text,
        [EnumeratorCancellation] CancellationToken ct);
}
