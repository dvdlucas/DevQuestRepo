namespace DevQuest.Entities;

public sealed class Question : AuditedEntity
{
    public int Id { get; set; }
    public int ModuleId { get; set; }
    public string Text { get; set; } = string.Empty;
    public string Prompt { get; set; } = string.Empty;
    public string Hint { get; set; } = string.Empty;
}
