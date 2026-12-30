namespace DevQuest.Entities;

public sealed class RewardItem : AuditedEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Price { get; set; }
}
