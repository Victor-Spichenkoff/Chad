using System.Diagnostics;
using System.Text;
using Chad.Application.DTOs.Message;
using Chad.Application.Interfaces;
using Chad.Application.Interfaces.Services;
using Chad.Domain.Entities;
using Chad.Domain.Exceptions;
using Chad.Domain.Objects;
using Chad.Infrastructure.Extensions.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Chad.Infrastructure.Services;

public class MessageService: IMessageService
{
    private readonly ChadDbContext _context;
    private readonly IAiClient _ai;

    public MessageService(ChadDbContext context, IAiClient ai)
    {
        _context = context;
        _ai = ai;
    }


    public async IAsyncEnumerable<string> SendAsync(Guid conversationId, string text, CancellationToken ct)
    {
        var conversation = await _context.Conversations
            .Where(c => c.Id == conversationId)
            .Include(c => c.CurrentModel)
            .FirstOrDefaultAsync(ct);
        if (conversation == null)
            throw new NotFoundException("Conversation not found");

        var model = conversation.CurrentModel;

        var lastMessage = await _context.Messages.GetLastMessage(conversationId, ct);

        var userMessage = new Message(
                text,
                "user",
                conversationId,
                lastMessage?.Id);


        // 🟢 salvar a pergunta
        await _context.AddAsync(userMessage, ct);


        var systemMessages = await _context.Messages.AsNoTracking()
            .Where(m => m.ConversationId == conversationId && m.Status == MessageStatus.Ok && m.Role == "system")
            .ToListAsync(ct);

        // pegar últimas 20 (tanto faz o jeito)
        var last20Messages = await _context.Messages.AsNoTracking()
            .Where(m => m.ConversationId == conversationId
                        && m.Status == MessageStatus.Ok)
            .OrderByDescending(m => m.Id).Take(20)   // limita custo e contexto
            .OrderBy(m => m.Id)
            .ToListAsync(ct);

        IEnumerable<MessageItem> history = [];

        if(systemMessages.Count == 0)
            systemMessages.Add(
                new Message(
                    "You are a helpful assistant. Use less than 1000 char. Answer the same language the other messages",
                    "system",
                    conversationId));

        foreach (var m in systemMessages)
        {
            history.Append(new MessageItem() { Message = m.Content, Role = MessageRole.System });
        }
        foreach (var m in last20Messages)
        {
            // não contar 2 vezes
            if (m.Role == "system")
                continue;
            history.Append(new MessageItem()
            {
                Message = m.Content,
                Role = m.Role == "user" ? MessageRole.User : MessageRole.Assistant
            });
        }

        var answer = new Message(
            text,
            "assistant",
            conversationId,
            lastMessage?.Id,
            MessageStatus.Streaming,
            model.Id);

        await _context.AddAsync(answer, ct);


        var buffer = new StringBuilder();
        var lastSave = Stopwatch.StartNew();
        var completed = false;

        try
        {
            await foreach (var chunk in _ai.StreamAsync(model, history, ct))
            {
                buffer.Append(chunk);
                yield return chunk;        // aqui envia ao cliente

                if (lastSave.Elapsed > TimeSpan.FromSeconds(2))
                {
                    answer.UpdateMessage(buffer.ToString());
                    await _context.SaveChangesAsync(ct);   // salvamento parcial
                    lastSave.Restart();
                }
            }
            completed = true;
        }
        finally
        {
            answer.UpdateMessage(buffer.ToString());
            var finalStatus = completed ? MessageStatus.Ok
                : ct.IsCancellationRequested ? MessageStatus.Canceled
                : MessageStatus.Error;
            answer.UpdateStatus(finalStatus);
            // ct - Pode ter cancelado, mas aqui quer forçar o salvamento
            await _context.SaveChangesAsync(CancellationToken.None);
        }
    }

    public Task<IList<MessageResponse>> GetMessagesByConversation(Guid conversationId, int page, int take = 10)
    {
        throw new NotImplementedException();
    }

    public Task<MessageResponse> UpdateMessage(Guid conversationId, UpdateMessageRequest conversation)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteMessage(Guid conversationId)
    {
        throw new NotImplementedException();
    }
}
