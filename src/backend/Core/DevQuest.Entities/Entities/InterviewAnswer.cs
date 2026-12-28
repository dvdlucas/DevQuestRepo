namespace DevQuest.Entities;

public sealed class InterviewAnswer
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ModuleId { get; set; }
    public string Text { get; set; } = string.Empty;
    public DateTimeOffset Updated { get; set; }
}
