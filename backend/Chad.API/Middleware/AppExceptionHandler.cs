using Chad.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Chad.API.Middleware;

public class AppExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetailsService;

    public AppExceptionHandler(IProblemDetailsService problemDetailsService)
    {
        _problemDetailsService = problemDetailsService;
    }

    private static readonly Dictionary<Type, (int, string)> StatusCodeMap = new()
    {
        [typeof(NotFoundException)] = (StatusCodes.Status404NotFound, "Recurso não encontrado"),
        [typeof(BadRequestException)] = (StatusCodes.Status400BadRequest, "Erro na requisição"),
        [typeof(UnauthorizedException)] = (StatusCodes.Status401Unauthorized, "Não autorizado"),
        [typeof(ForbiddenException)] = (StatusCodes.Status403Forbidden, "Acesso proibido"),
        [typeof(UnprocessableEntity)] = (StatusCodes.Status422UnprocessableEntity, "Entidade improcessável"),
        [typeof(ConflictException)] = (StatusCodes.Status409Conflict, "Conflito"),
    };


    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (!StatusCodeMap.TryGetValue(exception.GetType(), out var entry))
            return false;

        var (statusCode, title) = StatusCodeMap[exception.GetType()];

        httpContext.Response.StatusCode = statusCode;

        // adicionar depois de statusCode + title:
        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = exception.Message,
            Instance = httpContext.Request.Path,
        };


        // automatiza tudo
        // content-type = application/problem+json (alguns clientes usam)
        // type adequado no ProblemaDetails (default do RFC)
        // adiciona configs vindas do AddProblemDetails
        var result = await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = problemDetails
        });

        // IMPORTANTE: Se o TryWriteAsync falhar, escreve manualmente (Bug silencioso)
        if (!result)
        {
            problemDetails.Type = "https://tools.ietf.org/html/rfc9110";
            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
        }

        // garante que o próximo handler não precise ser usado
        return true;
    }
}
