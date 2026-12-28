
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
    public int Balance => Entries.Sum(e => e.Delta);

    public void RequireVersion(int expected)
    {
        if (expected != Version) throw new Rule("Dados alterados. Atualize e tente novamente.");
    }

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
            if (Balance > 0) entries.Add(new(d, "Dia sem estudo", -Math.Min(50, Balance)));
        }
        Checked = today;
        Version++;
    }
    public void Buy(int id, DateOnly day)
    {
        if (id < 0 || id >= Shop.Count) throw new Rule("Prêmio inválido.");
        var item = Shop[id];
        if (id == 0 && (Today(day) > 0 || Rest(day))) throw new Rule("Folga disponível apenas antes de estudar e uma vez por dia.");
        if (Balance < item.Price) throw new Rule("Saldo insuficiente.");
        entries.Add(new(day, item.Name, -item.Price));
        Version++;
    }
    public bool[] Submit(Lesson[] course, int index, string choice, string answer, DateOnly day)
    {
        if (index != Passed % course.Length || (Passed >= course.Length && Today(day) > 0))
            throw new Rule("Módulo indisponível. Confira a trilha.");
        var lesson = course[index];
        bool[] result = [choice == lesson.Options[0], lesson.Answers.Any(a => string.Equals(a, answer.Trim(), StringComparison.OrdinalIgnoreCase))];
        if (result.All(x => x))
        {
            if (Today(day) == 0) Streak++;
            Checked = day;
            entries.Add(new(day, (Passed >= course.Length ? "Revisão • " : "") + lesson.Title, 100));
            Passed++;
            Version++;
        }
        return result;
    }
}
