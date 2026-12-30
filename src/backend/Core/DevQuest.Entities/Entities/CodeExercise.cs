namespace DevQuest.Entities;

public sealed class CodeExercise : AuditedEntity
{
    public int Id { get; set; }
    public int ModuleId { get; set; }
    public string Starter { get; set; } = string.Empty;
}
