using DevQuest.Entities;
using DevQuest.Repository.Interface;
using DevQuest.Service.Interfaces;

namespace DevQuest.Services;

public sealed class JourneyService(
    IJourneyRepository journeys,
    ICourseRepository courses,
    TimeProvider clock) : IJourneyService
{
    public Task<IReadOnlyList<Entry>> HistoryAsync(CancellationToken ct) =>
        journeys.HistoryAsync(ct);

    public async Task<Result<JourneyResult>> OpenAsync(CancellationToken ct)
    {
        var (state, day) = await StartDayAsync(ct);
        var topics = await courses.GetTopicsAsync(ct);
        return Result<JourneyResult>.Success(new JourneyResult(state.Journey, topics, day));
    }

    public async Task<Result<JourneyResult>> SubmitAsync(
        int version, int moduleId, string choice, string answer, CancellationToken ct)
    {
        var (state, day) = await StartDayAsync(ct);
        var journey = state.Journey;
        if (journey.CheckVersion(version).Error is Failure conflict)
            return Result<JourneyResult>.Fail(conflict);

        var topics = await courses.GetTopicsAsync(ct);
        var lessons = topics.SelectMany(t => t.Lessons).ToArray();
        var index = Array.FindIndex(lessons, lesson => lesson.Id == moduleId);
        if (index < 0 || !lessons[index].Options.Contains(choice))
            return Result<JourneyResult>.Fail(Failure.InvalidChoice);

        var previous = journey.Passed;
        var attempt = journey.Submit(lessons, index, choice, answer, day);
        if (attempt.Error is Failure rejection) return Result<JourneyResult>.Fail(rejection);

        var answers = attempt.Value;
        journeys.AddAttempt(new Attempt
        {
            UserId = state.User.Id,
            ModuleId = moduleId,
            ChoiceCorrect = answers[0],
            AnswerCorrect = answers[1],
            Created = clock.GetUtcNow()
        });

        if (journey.Passed > previous)
        {
            journeys.AddProgress(new Progress
            {
                UserId = state.User.Id,
                ModuleId = moduleId,
                Day = day,
                Review = previous >= lessons.Length
            });
            journeys.AddTransaction(ToTransaction(state.User.Id, journey.Entries[^1]));
            UpdateProgress(state);
        }

        return Result<JourneyResult>.Success(new JourneyResult(journey, topics, day, answers));
    }

    public async Task<Result<JourneyResult>> RedeemAsync(int version, int rewardId, CancellationToken ct)
    {
        var (state, day) = await StartDayAsync(ct);
        var journey = state.Journey;
        if (journey.CheckVersion(version).Error is Failure conflict)
            return Result<JourneyResult>.Fail(conflict);
        var purchase = journey.Buy(rewardId, day);
        if (purchase.Error is Failure rejection) return Result<JourneyResult>.Fail(rejection);

        UpdateProgress(state);
        var redemption = new Redemption { UserId = state.User.Id, RewardId = rewardId };
        var debit = ToTransaction(state.User.Id, journey.Entries[^1]);
        await journeys.AddRedemptionAsync(redemption, debit, ct);

        var topics = await courses.GetTopicsAsync(ct);
        return Result<JourneyResult>.Success(new JourneyResult(journey, topics, day));
    }

    private async Task<(JourneyState State, DateOnly Day)> StartDayAsync(CancellationToken ct)
    {
        var state = await journeys.LoadForUpdateAsync(ct);
        var day = DateOnly.FromDateTime(clock.GetLocalNow().Date);
        var journey = state.Journey;
        var previousEntries = journey.Entries.Count;

        journey.CloseDays(day);
        foreach (var penalty in journey.Entries.Skip(previousEntries))
            journeys.AddTransaction(ToTransaction(state.User.Id, penalty));

        UpdateProgress(state);
        return (state, day);
    }

    private static void UpdateProgress(JourneyState state)
    {
        state.User.Passed = state.Journey.Passed;
        state.User.Version = state.Journey.Version;
        state.Streak.Days = state.Journey.Streak;
        state.Streak.Checked = state.Journey.Checked;
    }

    private static XpTransaction ToTransaction(int userId, Entry entry) =>
        new() { UserId = userId, Day = entry.Day, Label = entry.Label, Delta = entry.Delta };
}
