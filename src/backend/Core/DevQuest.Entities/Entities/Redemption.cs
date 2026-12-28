namespace DevQuest.Entities;

public sealed class Redemption
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int RewardId { get; set; }
    public int TransactionId { get; set; }
}
