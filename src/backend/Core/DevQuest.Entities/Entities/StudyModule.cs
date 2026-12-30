namespace DevQuest.Entities;

public sealed class StudyModule : AuditedEntity
{
    public string Interview { get; set; } = string.Empty;
    public int Id { get; set; }
    public int DayId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Guide { get; set; } = string.Empty;
    public string Task { get; set; } = string.Empty;
}
