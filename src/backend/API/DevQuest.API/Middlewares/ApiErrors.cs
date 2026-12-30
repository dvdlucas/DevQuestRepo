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
            OperationCanceledException => (408, "timeout", "Tempo esgotado."),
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
