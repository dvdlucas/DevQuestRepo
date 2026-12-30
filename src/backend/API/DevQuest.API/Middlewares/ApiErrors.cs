using DevQuest.Entities;
using DevQuest.Services;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;

namespace DevQuest.API.Middlewares;

public sealed record ApiError(string Code, string Error, string TraceId)
{
    public static ApiError InvalidRequest(HttpContext context) =>
        new("validation_error", "Confira os campos obrigatórios e o formato dos dados.", context.TraceIdentifier);
}

public sealed class ApiErrors(ILogger<ApiErrors> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken token)
    {
        var (status, code, message) = exception switch
        {
            PracticeBusyException => (429, "practice_busy", "Tente novamente em alguns segundos."),
            OperationCanceledException => (408, "timeout", "Tempo esgotado."),
            Rule rule => (409, "business_rule", rule.Message),
            ValidationException => (400, "validation_error", "Confira os campos e os limites de tamanho."),
            BadHttpRequestException bad => (bad.StatusCode, "invalid_request", "Requisição inválida."),
            _ => (500, "internal_error", "Não foi possível concluir a operação.")
        };
        if (status >= 500)
            logger.LogError("Unexpected {ErrorType} on request {TraceId}", exception.GetType().Name, context.TraceIdentifier);

        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(new ApiError(code, message, context.TraceIdentifier), token);
        return true;
    }
}
