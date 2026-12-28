using DevQuest.Entities;

namespace DevQuest.Service.Interfaces;

public interface IJourneyService
{
    Task<JourneyResult> OpenAsync(CancellationToken ct);
    Task<JourneyResult> SubmitAsync(int version, int moduleId, string choice, string answer, CancellationToken ct);
    Task<JourneyResult> RedeemAsync(int version, int rewardId, CancellationToken ct);
    Task<IReadOnlyList<Entry>> HistoryAsync(CancellationToken ct);
}

public sealed record JourneyResult(Journey Journey, Topic[] Topics, DateOnly Day, bool[]? Answers = null);
