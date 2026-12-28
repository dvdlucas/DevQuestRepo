namespace DevQuest.Entities;

public sealed class Attempt
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ModuleId { get; set; }
    public bool ChoiceCorrect { get; set; }
    public bool AnswerCorrect { get; set; }
    public DateTimeOffset Created { get; set; }
}
