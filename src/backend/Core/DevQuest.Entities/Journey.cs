namespace DevQuest.Entities;

public sealed class Journey
{
    private readonly List<Entry> entries;
    public Journey() : this(0, 0, 0, null, []) { }

    public Journey(int version, int passed, int streak, DateOnly? @checked, IReadOnlyList<Entry> entries)
    {
        Version = version;
        Passed = passed;
        Streak = streak;
        Checked = @checked;
        this.entries = [.. entries];
    }
    public IReadOnlyList<Entry> Entries => entries.AsReadOnly();
    public int Version { get; private set; }
    public int Passed { get; private set; }
    public int Streak { get; private set; }
    public DateOnly? Checked { get; private set; }
    public XpPolicy Xp { get; init; } = XpPolicy.Default;
    public int Balance => Entries.Sum(e => e.Delta);

    public Result CheckVersion(int expected) =>
        expected == Version ? Result.Success() : Result.Fail(Failure.StaleVersion);

    public int Today(DateOnly day) => Entries.Count(e => e.Day == day && e.Delta > 0);
    public bool Rest(DateOnly day) => Entries.Any(e => e.Day == day && e.Label == Shop[0].Name);
    public required IReadOnlyList<Reward> Shop { get; init; }
    public void CloseDays(DateOnly today)
    {
        if (Checked is not DateOnly start || start >= today) return;
        for (var d = start; d < today; d = d.AddDays(1))
        {
            if (Today(d) > 0 || Rest(d)) continue;
            Streak = 0;
            if (Balance > 0) entries.Add(new(d, "Dia sem estudo", -Math.Min(Xp.DailyPenalty, Balance)));
        }
        Checked = today;
        Version++;
    }
    public Result Buy(int id, DateOnly day)
    {
        if (id < 0 || id >= Shop.Count) return Result.Fail(Failure.RewardNotFound);
        var item = Shop[id];
        if (id == 0 && (Today(day) > 0 || Rest(day))) return Result.Fail(Failure.RestUnavailable);
        if (Balance < item.Price) return Result.Fail(Failure.InsufficientBalance);
        entries.Add(new(day, item.Name, -item.Price));
        Version++;
        return Result.Success();
    }

    public Result<bool[]> Submit(Lesson[] course, int index, string choice, string answer, DateOnly day)
    {
        if (index != Passed % course.Length || (Passed >= course.Length && Today(day) > 0))
            return Result<bool[]>.Fail(Failure.ModuleLocked);
        var lesson = course[index];
        bool[] result = [choice == lesson.Options[0], lesson.Answers.Any(a => string.Equals(a, answer.Trim(), StringComparison.OrdinalIgnoreCase))];
        if (result.All(x => x))
        {
            if (Today(day) == 0) Streak++;
            Checked = day;
            var review = Passed >= course.Length;
            var label = review ? "Revisão • " + lesson.Title : lesson.Title;
            entries.Add(new(day, label, review ? Xp.Review : Xp.Module));
            Passed++;
            Version++;
        }
        return Result<bool[]>.Success(result);
    }
}
