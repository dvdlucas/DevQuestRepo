using DevQuest.Entities;
using Xunit;
namespace DevQuest.UnitTests;

public class JourneyTests
{
    private readonly DateOnly day = new(2026, 1, 1);
    private readonly Journey journey = new() { Shop = [new("Dia de folga", 300)] };
    private readonly Lesson[] course = Enumerable.Range(0, 4).Select(i =>
        new Lesson($"Aula {i}", "", "", "", "", "", ["A", "B"], "", ["SRP"], "")).ToArray();

    private void Pass(int i) => journey.Submit(course, i, "A", " srp ", day);

    [Theory]
    [InlineData("A", "DIP")]
    [InlineData("B", "SRP")]
    public void PartialAnswerDoesNotAdvance(string option, string answer)
    {
        journey.Submit(course, 0, option, answer, day);
        Assert.Equal(0, journey.Passed);
        Assert.Empty(journey.Entries);
    }

    [Fact]
    public void CannotSkipOrRepeatLesson()
    {
        Assert.Throws<Rule>(() => Pass(1));
        Pass(0);
        Assert.Throws<Rule>(() => Pass(0));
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
        Assert.Throws<Rule>(() => journey.Buy(0, day));
        for (int i = 0; i < 4; i++) Pass(i);
        Assert.Throws<Rule>(() => journey.Buy(0, day));
        journey.Buy(0, day.AddDays(1));
        journey.CloseDays(day.AddDays(2));
        Assert.Equal(1, journey.Streak);
        Assert.Equal(100, journey.Balance);
    }

    [Fact]
    public void ReviewIsLimitedToOncePerDay()
    {
        for (int i = 0; i < 4; i++) Pass(i);
        Assert.Throws<Rule>(() => Pass(0));
        journey.Submit(course, 0, "A", "SRP", day.AddDays(1));
        Assert.Throws<Rule>(() => journey.Submit(course, 1, "A", "SRP", day.AddDays(1)));
        Assert.Equal(2, journey.Streak);
    }
}
