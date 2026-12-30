using DevQuest.API.Model.Request;
using DevQuest.API.Model.Response;
using DevQuest.Entities;
namespace DevQuest.Application.Interface;
public interface IJourneyApp
{
    Task<Result<JourneyResponse>> GetAsync(CancellationToken ct);
    Task<IReadOnlyList<Entry>> HistoryAsync(CancellationToken ct);
    Task<Result<JourneyResponse>> SubmitAsync(SubmitLessonRequest request, CancellationToken ct);
    Task<Result<JourneyResponse>> RedeemAsync(RedeemRewardRequest request, CancellationToken ct);
}
