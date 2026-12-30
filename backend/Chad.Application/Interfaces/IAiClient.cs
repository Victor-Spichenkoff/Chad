using Chad.Domain.Entities;
using Chad.Domain.Objects;

namespace Chad.Application.Interfaces;

public interface IAiClient
{
    /*
     * Enviar histórico junto, limitar em quantas mensagens quiser antes de colocara qui
     * Adicionar o HistoryChat
     *
     */
    IAsyncEnumerable<string> StreamAsync(Model modelDetails, IEnumerable<MessageItem> history, CancellationToken ct);
}
