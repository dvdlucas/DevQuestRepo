namespace DevQuest.Entities;

public sealed class CodeSubmission
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ExerciseId { get; set; }
    public string Text { get; set; } = string.Empty;
    public DateTimeOffset Updated { get; set; }
}
