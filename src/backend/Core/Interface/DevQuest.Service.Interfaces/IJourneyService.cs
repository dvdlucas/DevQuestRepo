using DevQuest.Entities;

namespace DevQuest.Service.Interfaces;

public interface IJourneyService
{
    Task<Result<JourneyResult>> OpenAsync(CancellationToken ct);
    Task<Result<JourneyResult>> SubmitAsync(int version, int moduleId, string choice, string answer, CancellationToken ct);
    Task<Result<JourneyResult>> RedeemAsync(int version, int rewardId, CancellationToken ct);
    Task<IReadOnlyList<Entry>> HistoryAsync(CancellationToken ct);
}

public sealed record JourneyResult(Journey Journey, Topic[] Topics, DateOnly Day, bool[]? Answers = null);
