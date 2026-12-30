namespace DevQuest.Entities;

public sealed class StudyPlan : AuditedEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
