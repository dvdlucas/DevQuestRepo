using DevQuest.Entities;
using DevQuest.API.Model.Request;
using DevQuest.API.Model.Response;
namespace DevQuest.Application.Interface;
public interface IPracticeApp
{
    Task<Result<Review>> EvaluateAsync(string mode, AnalyzeCodeRequest request, CancellationToken ct);
    Task<Result<DraftResponse>> GetDraftAsync(int id, CancellationToken ct);
    Task<Result> SaveDraftAsync(int id, SaveDraftRequest request, CancellationToken ct);
}
