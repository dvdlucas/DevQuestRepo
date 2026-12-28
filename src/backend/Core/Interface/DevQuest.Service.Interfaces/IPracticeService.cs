using DevQuest.API.Model.Response;

namespace DevQuest.Service.Interfaces;

public interface IPracticeService
{
    Task<Review> EvaluateAsync(string mode, string code, CancellationToken ct);
    Task<DraftResult> GetDraftAsync(int moduleId, CancellationToken ct);
    Task SaveDraftAsync(int moduleId, string? code, string? interview, CancellationToken ct);
}

public sealed record DraftResult(string? Code, string? Interview, string? Starter);
