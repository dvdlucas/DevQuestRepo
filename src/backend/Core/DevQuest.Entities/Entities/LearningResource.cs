namespace DevQuest.Entities;

public sealed class LearningResource : AuditedEntity
{
    public int Id { get; set; }
    public int ModuleId { get; set; }
    public string Video { get; set; } = string.Empty;
    public string Doc { get; set; } = string.Empty;
}
