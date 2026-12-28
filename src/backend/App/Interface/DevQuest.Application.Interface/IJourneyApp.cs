using DevQuest.API.Model.Request;
using DevQuest.API.Model.Response;
using DevQuest.Entities;
namespace DevQuest.Application.Interface;
public interface IJourneyApp
{
    Task<JourneyResponse> GetAsync(CancellationToken ct);
    Task<IReadOnlyList<Entry>> HistoryAsync(CancellationToken ct);
    Task<JourneyResponse> SubmitAsync(SubmitLessonRequest request, CancellationToken ct);
    Task<JourneyResponse> RedeemAsync(RedeemRewardRequest request, CancellationToken ct);
}
