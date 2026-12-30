namespace DevQuest.Entities;

public abstract class AuditedEntity
{
    public DateTimeOffset? CreatedAt { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }
}
