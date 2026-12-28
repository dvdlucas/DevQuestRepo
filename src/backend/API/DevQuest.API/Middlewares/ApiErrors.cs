using DevQuest.Entities;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;

namespace DevQuest.API.Middlewares;

public sealed class ApiErrors(ILogger<ApiErrors> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken token)
    {
        var (status, message) = exception switch
        {
            DevQuest.Services.PracticeBusyException => (429, "Tente novamente."),
            OperationCanceledException => (408, "Tempo esgotado."),
            Rule rule => (409, rule.Message),
            ValidationException validation => (400, validation.Errors.First().ErrorMessage),
            _ => (500, "Não foi possível concluir a operação.")
        };
        logger.LogWarning("Request {TraceId} on {Path} returned {Status}", context.TraceIdentifier, context.Request.Path, status);
        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(new { error = message }, token);
        return true;
    }
}
