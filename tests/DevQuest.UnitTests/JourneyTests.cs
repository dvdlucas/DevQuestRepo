using DevQuest.Entities;
using Xunit;
namespace DevQuest.UnitTests;

public class JourneyTests
{
    private readonly DateOnly day = new(2026, 1, 1);
    private readonly Journey journey = new() { Shop = [new("Dia de folga", 300)] };
    private readonly Lesson[] course = Enumerable.Range(0, 4).Select(i =>
        new Lesson($"Aula {i}", "", "", "", "", "", ["A", "B"], "", ["SRP"], "")).ToArray();

    private Result<bool[]> Pass(int i) => journey.Submit(course, i, "A", " srp ", day);

    [Fact]
    public void PolicyUsesSeparateCreditsAndPreservesHistory()
    {
        var ledger = new Journey(1, 3, 1, day, [new Entry(day, "Anterior", 100)])
        {
            Shop = journey.Shop,
            Xp = new XpPolicy(125, 40, 15)
        };
        ledger.Submit(course, 3, "A", "SRP", day);
        ledger.Submit(course, 0, "A", "SRP", day.AddDays(1));
        ledger.CloseDays(day.AddDays(3));
        ledger.CloseDays(day.AddDays(3));
        Assert.Equal(new[] { 100, 125, 40, -15 }, ledger.Entries.Select(e => e.Delta));
        Assert.Equal(250, ledger.Balance);
    }

    [Theory]
    [InlineData(0, 10, 10)]
    [InlineData(10, -1, 10)]
    [InlineData(10, 10, 10001)]
    public void RejectInvalidXp(int module, int review, int penalty) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new XpPolicy(module, review, penalty));

    [Theory]
    [InlineData("A", "DIP")]
    [InlineData("B", "SRP")]
    public void PartialAnswerDoesNotAdvance(string option, string answer)
    {
        var attempt = journey.Submit(course, 0, option, answer, day);
        Assert.True(attempt.IsSuccess);
        Assert.Contains(false, attempt.Value);
        Assert.Equal(0, journey.Passed);
        Assert.Empty(journey.Entries);
    }

    [Fact]
    public void InvalidRewardAndStaleVersionLeaveJourneyUnchanged()
    {
        Assert.Equal(Failure.RewardNotFound, journey.Buy(99, day).Error);
        Assert.Equal(Failure.StaleVersion, journey.CheckVersion(1).Error);
        Assert.Equal(0, journey.Version);
        Assert.Empty(journey.Entries);
    }

    [Fact]
    public void CannotSkipOrRepeatLesson()
    {
        Assert.Equal(Failure.ModuleLocked, Pass(1).Error);
        Pass(0);
        Assert.Equal(Failure.ModuleLocked, Pass(0).Error);
        Assert.Equal(100, journey.Balance);
    }

    [Fact]
    public void PenaltiesAreIdempotentAndCapped()
    {
        Pass(0);
        journey.CloseDays(day.AddDays(2));
        journey.CloseDays(day.AddDays(2));
        Assert.Equal(50, journey.Balance);
        journey.CloseDays(day.AddDays(7));
        Assert.Equal(0, journey.Balance);
        Assert.Equal(0, journey.Streak);
    }

    [Fact]
    public void RestProtectsOneDay()
    {
        Assert.Equal(Failure.InsufficientBalance, journey.Buy(0, day).Error);
        for (int i = 0; i < 4; i++) Pass(i);
        Assert.Equal(Failure.RestUnavailable, journey.Buy(0, day).Error);
        Assert.True(journey.Buy(0, day.AddDays(1)).IsSuccess);
        journey.CloseDays(day.AddDays(2));
        Assert.Equal(1, journey.Streak);
        Assert.Equal(100, journey.Balance);
    }

    [Fact]
    public void ReviewIsLimitedToOncePerDay()
    {
        for (int i = 0; i < 4; i++) Pass(i);
        Assert.Equal(Failure.ModuleLocked, Pass(0).Error);
        journey.Submit(course, 0, "A", "SRP", day.AddDays(1));
        Assert.Equal(Failure.ModuleLocked, journey.Submit(course, 1, "A", "SRP", day.AddDays(1)).Error);
        Assert.Equal(2, journey.Streak);
    }
}
