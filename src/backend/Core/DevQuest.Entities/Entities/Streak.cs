namespace DevQuest.Entities;

public sealed class Streak : AuditedEntity
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int Days { get; set; }
    public DateOnly? Checked { get; set; }
}
