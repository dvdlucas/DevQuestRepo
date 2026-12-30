namespace DevQuest.Entities;

public sealed class User : AuditedEntity
{
    public int Id { get; set; }
    public int ActivePlanId { get; set; } = 1;
    public int Version { get; set; }
    public int Passed { get; set; }
}
