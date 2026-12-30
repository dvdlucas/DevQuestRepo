namespace DevQuest.Entities;

public sealed class CodeSubmission : AuditedEntity
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ExerciseId { get; set; }
    public string Text { get; set; } = string.Empty;
}
