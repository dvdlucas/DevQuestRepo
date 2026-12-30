using DevQuest.API.Middlewares;
using DevQuest.Entities;
using Microsoft.AspNetCore.Mvc;

namespace DevQuest.API.Extensions;

internal static class ResultHttp
{
    public static ActionResult<T> Respond<T>(this ControllerBase controller, Result<T> result) where T : notnull
    {
        if (result.Error is Failure failure) return controller.Refusal(failure);
        return controller.Ok(result.Value);
    }

    public static IActionResult Respond(this ControllerBase controller, Result result) =>
        result.Error is Failure failure ? controller.Refusal(failure) : controller.NoContent();

    private static ObjectResult Refusal(this ControllerBase controller, Failure failure)
    {
        var (status, code, message) = failure switch
        {
            Failure.PlanIncomplete => Conflict("Preencha nome dos dias, guia, tarefa e questionário de cada módulo. As alternativas devem ser diferentes."),
            Failure.DraftNotFound => (404, "draft_not_found", "Trilha não encontrada."),
            Failure.InvalidInput => (400, "validation_error", "Confira os campos e os limites de tamanho."),
            Failure.PracticeBusy => (429, "practice_busy", "Tente novamente em alguns segundos."),
            Failure.StaleVersion => Conflict("Dados alterados. Atualize e tente novamente."),
            Failure.InsufficientBalance => Conflict("Saldo insuficiente."),
            Failure.RewardNotFound => Conflict("Prêmio inválido."),
            Failure.RestUnavailable => Conflict("Folga disponível apenas antes de estudar e uma vez por dia."),
            Failure.ModuleLocked => Conflict("Módulo indisponível. Confira a trilha."),
            Failure.InvalidChoice => Conflict("Módulo ou alternativa inválida."),
            Failure.EditorUnavailable => Conflict("Não há editor neste módulo."),
            _ => throw new ArgumentOutOfRangeException(nameof(failure))
        };

        return controller.StatusCode(status, new ApiError(code, message, controller.HttpContext.TraceIdentifier));
    }

    private static (int, string, string) Conflict(string message) => (409, "business_rule", message);
}
