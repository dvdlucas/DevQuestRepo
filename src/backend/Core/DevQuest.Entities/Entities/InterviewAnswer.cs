namespace DevQuest.Entities;

public sealed class InterviewAnswer : AuditedEntity
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ModuleId { get; set; }
    public string Text { get; set; } = string.Empty;
}
