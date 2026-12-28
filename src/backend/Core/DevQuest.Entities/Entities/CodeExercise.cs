namespace DevQuest.Entities;

public sealed class CodeExercise
{
    public int Id { get; set; }
    public int ModuleId { get; set; }
    public string Starter { get; set; } = string.Empty;
}
