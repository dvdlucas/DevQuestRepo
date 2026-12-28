using DevQuest.Entities;

namespace DevQuest.Repository.Interface;

public interface IJourneyRepository
{
    Task<JourneyState> LoadForUpdateAsync(CancellationToken ct);
    void AddAttempt(Attempt attempt);
    void AddProgress(Progress progress);
    void AddTransaction(XpTransaction transaction);
    Task AddRedemptionAsync(Redemption redemption, XpTransaction debit, CancellationToken ct);
    Task<IReadOnlyList<Entry>> HistoryAsync(CancellationToken ct);
}

public sealed record JourneyState(User User, Streak Streak, Journey Journey);
