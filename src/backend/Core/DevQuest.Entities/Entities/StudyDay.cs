namespace DevQuest.Entities;

public sealed class StudyDay : AuditedEntity
{
    public int Id { get; set; }
    public int PlanId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Lab { get; set; } = string.Empty;
}
