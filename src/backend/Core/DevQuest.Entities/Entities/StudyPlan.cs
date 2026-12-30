namespace DevQuest.Entities;

public sealed class StudyPlan : AuditedEntity
{
    public Guid? SourceDraftId { get; set; }
    public int? DraftVersion { get; set; }
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
