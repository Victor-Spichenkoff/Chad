using System.Runtime.CompilerServices;
using Chad.Application.Interfaces;
using Chad.Domain.Objects;
using OpenAI.Chat;

namespace Chad.Infrastructure.Client;

public class OpenAiClient(ChatClient client) : IAiClient
{
    /*
     * Enviar histórico junto, limitar em quantas mensagens quiser
     * Adicionar o HistoryChat
     *
     */
    public async IAsyncEnumerable<string> StreamAsync(
        IEnumerable<MessageItem> history,
        [EnumeratorCancellation] CancellationToken ct)
    {
        var messages = history.Select(m => m.Role == MessageRole.User
            ? (OpenAI.Chat.ChatMessage)new UserChatMessage(m.Message)
            : new AssistantChatMessage(m.Message)).ToList();

        await foreach (var update in client.CompleteChatStreamingAsync(messages, cancellationToken: ct))
        foreach (var part in update.ContentUpdate)
            if (!string.IsNullOrEmpty(part.Text))
                yield return part.Text;
    }
}
