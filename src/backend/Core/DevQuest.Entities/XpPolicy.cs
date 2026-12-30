namespace DevQuest.Entities;

public sealed record XpPolicy
{
    public static XpPolicy Default { get; } = new(100, 100, 50);

    public XpPolicy(int module, int review, int dailyPenalty)
    {
        Module = Validate(module, nameof(module));
        Review = Validate(review, nameof(review));
        DailyPenalty = Validate(dailyPenalty, nameof(dailyPenalty));
    }

    public int Module { get; }
    public int Review { get; }
    public int DailyPenalty { get; }

    private static int Validate(int value, string name) =>
        value is >= 1 and <= 10_000 ? value :
            throw new ArgumentOutOfRangeException(name, "O valor de XP deve ficar entre 1 e 10.000.");
}
