namespace DevQuest.Entities;

public sealed class XpTransaction
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public DateOnly Day { get; set; }
    public string Label { get; set; } = string.Empty;
    public int Delta { get; set; }
}
