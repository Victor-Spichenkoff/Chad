using System.Text.Json;
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace Chad.API.Controllers.V1;


[ApiController]
[ApiVersion("1.0")]
[Route("v1/chat")]
public class SimulateChatController : ChadController
{
    private static int Count = 0;


    /*
     *Simula uma chamada para API
     * Vai demorar 3/8s antes de devolver qualquer oicsa
     *
     */
    [HttpPost("completions")]
    public async Task<IResult> SimulateCall([FromBody] ChatRequest req, [FromHeader] string? ApiKey)
    {
        var context = HttpContext;

        // 1. Valida API Key
        if (context.Request.Headers.Authorization != "Bearer sk-teste" && ApiKey != "Bearer sk-teste")
            return Results.Json(new { error = new {
                message = "Incorrect API key provided",
                type = "invalid_request_error",
                code = "invalid_api_key" } }, statusCode: 401);

        // 2. Simula a "IA pensando" (3 a 8 segundos)
        await Task.Delay(Random.Shared.Next(3000, 8000), context.RequestAborted);

        var id = $"chatcmpl-{Guid.NewGuid():N}";
        var created = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var resposta = "Olá! Esta é uma resposta simulada do assistente: " + Count;
        Count++;

        // 3a. Resposta completa de uma vez
        if (!req.Stream)
            return Results.Ok(new {
                id, @object = "chat.completion", created, model = req.Model,
                choices = new[] { new {
                    index = 0,
                    message = new { role = "assistant", content = resposta },
                    finish_reason = "stop" } },
                usage = new { prompt_tokens = 10, completion_tokens = 12, total_tokens = 22 }
            });

        // 3b. Streaming: manda palavra por palavra (SSE)
        context.Response.ContentType = "text/event-stream";

        async Task Enviar(object delta, string? finish)
        {
            var chunk = new {
                id, @object = "chat.completion.chunk", created, model = req.Model,
                choices = new[] { new { index = 0, delta, finish_reason = finish } } };
            await context.Response.WriteAsync($"data: {JsonSerializer.Serialize(chunk)}\n\n", context.RequestAborted);
            await context.Response.Body.FlushAsync(context.RequestAborted);
        }

        await Enviar(new { role = "assistant" }, null);
        foreach (var palavra in resposta.Split(' '))
        {
            await Task.Delay(200, context.RequestAborted);
            await Enviar(new { content = palavra + " " }, null);
        }
        await Enviar(new { }, "stop");
        await context.Response.WriteAsync("data: [DONE]\n\n");
        return Results.Empty;
    }
}



public record ChatRequest(string Model, List<ChatMessage> Messages, bool Stream=true);
public record ChatMessage(string Role, string Content);
