namespace DevQuest.Entities;

public sealed class QuestionOption : AuditedEntity
{
    public int Id { get; set; }
    public int QuestionId { get; set; }
    public string Text { get; set; } = string.Empty;
    public bool Correct { get; set; }
    public bool Written { get; set; }
}
