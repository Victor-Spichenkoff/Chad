using System.Runtime.CompilerServices;
using Chad.Application.DTOs.Message;

namespace Chad.Application.Interfaces.Services;

public interface IMessageService: IScopedService
{
    public IAsyncEnumerable<string> SendAsync(
        Guid conversationId,  string text,
        [EnumeratorCancellation] CancellationToken ct);

    // Pega as últimas 10 mensagens mais recentes apenas, ignora system messages
    public Task<IList<MessageResponse>> GetMessagesByConversation(Guid conversationId, int page, int take = 10);

    public Task<MessageResponse> UpdateMessage(Guid messageId, UpdateMessageRequest message);

    /*
     * Deve deletar também os filhos daquela mensagem
     * por hora, apenas usa o createdAt
     */
    public Task<bool> DeleteMessage(Guid messageId);
}
