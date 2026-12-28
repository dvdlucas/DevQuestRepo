namespace DevQuest.Entities;

public sealed class Streak
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int Days { get; set; }
    public DateOnly? Checked { get; set; }
}
