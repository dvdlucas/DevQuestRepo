using DevQuest.API.Model.Request;
using DevQuest.API.Model.Response;
namespace DevQuest.Application.Interface;
public interface IPracticeApp
{
    Task<Review> EvaluateAsync(string mode, AnalyzeCodeRequest request, CancellationToken ct);
    Task<DraftResponse> GetDraftAsync(int id, CancellationToken ct);
    Task SaveDraftAsync(int id, SaveDraftRequest request, CancellationToken ct);
}
