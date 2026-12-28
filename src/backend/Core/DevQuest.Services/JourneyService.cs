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

    public async Task<JourneyResult> OpenAsync(CancellationToken ct)
    {
        var (state, day) = await StartDayAsync(ct);
        var topics = await courses.GetTopicsAsync(ct);
        return new JourneyResult(state.Journey, topics, day);
    }

    public async Task<JourneyResult> SubmitAsync(
        int version, int moduleId, string choice, string answer, CancellationToken ct)
    {
        var (state, day) = await StartDayAsync(ct);
        var journey = state.Journey;
        journey.RequireVersion(version);

        var topics = await courses.GetTopicsAsync(ct);
        var lessons = topics.SelectMany(t => t.Lessons).ToArray();
        if (moduleId < 0 || moduleId >= lessons.Length || !lessons[moduleId].Options.Contains(choice))
            throw new Rule("Módulo ou alternativa inválida.");

        var previous = journey.Passed;
        var answers = journey.Submit(lessons, moduleId, choice, answer, day);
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

        return new JourneyResult(journey, topics, day, answers);
    }

    public async Task<JourneyResult> RedeemAsync(int version, int rewardId, CancellationToken ct)
    {
        var (state, day) = await StartDayAsync(ct);
        var journey = state.Journey;
        journey.RequireVersion(version);
        journey.Buy(rewardId, day);

        UpdateProgress(state);
        var redemption = new Redemption { UserId = state.User.Id, RewardId = rewardId };
        var debit = ToTransaction(state.User.Id, journey.Entries[^1]);
        await journeys.AddRedemptionAsync(redemption, debit, ct);

        var topics = await courses.GetTopicsAsync(ct);
        return new JourneyResult(journey, topics, day);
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
