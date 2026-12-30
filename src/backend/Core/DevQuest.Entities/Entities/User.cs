namespace DevQuest.Entities;

public sealed class User : AuditedEntity
{
    public int Id { get; set; }
    public int Version { get; set; }
    public int Passed { get; set; }
}
