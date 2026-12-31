using System.ClientModel;
using System.Runtime.CompilerServices;
using Chad.Application.Interfaces;
using Chad.Domain.Entities;
using Chad.Domain.Objects;
using OpenAI;
using OpenAI.Chat;

namespace Chad.Infrastructure.Client;

public class OpenAiClient(ISecretProtector protector) : IAiClient
{
    private readonly ISecretProtector _protector = protector;

    public async IAsyncEnumerable<string> StreamAsync(
        Model modelDetails,
        IEnumerable<MessageItem> history,
        [EnumeratorCancellation] CancellationToken ct)
    {
        var key = _protector.Unprotect(modelDetails.EncryptedApiKey);
        var client = new OpenAI.Chat.ChatClient(
            modelDetails.ModelName,
            new ApiKeyCredential(key),
            new OpenAIClientOptions { Endpoint = new Uri(modelDetails.BaseUrl) });

        var messages = new List<OpenAI.Chat.ChatMessage>();

        // a primeira mensagem é sempre do system
        if(history?.FirstOrDefault() != null)
            messages.Add(new SystemChatMessage(history?.FirstOrDefault()?.Message));

        foreach (var m in history)
            messages.Add(m.Role == MessageRole.User
                ? new UserChatMessage(m.Message)
                : new AssistantChatMessage(m.Message));

        // quebra aqui
        await foreach (var update in client.CompleteChatStreamingAsync(messages, cancellationToken: ct))
        foreach (var part in update.ContentUpdate)
            if (!string.IsNullOrEmpty(part.Text))
                yield return part.Text;
    }
}
