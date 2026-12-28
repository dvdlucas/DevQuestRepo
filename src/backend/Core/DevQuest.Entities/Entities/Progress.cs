namespace DevQuest.Entities;

public sealed class Progress
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ModuleId { get; set; }
    public DateOnly Day { get; set; }
    public bool Review { get; set; }
}
