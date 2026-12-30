namespace DevQuest.Entities;

public sealed record Entry(DateOnly Day, string Label, int Delta);
public sealed record Reward(string Name, int Price);
public sealed record Lesson(string Title, string Guide, string Task, string Video, string Doc, string Question, string[] Options, string Prompt, string[] Answers, string Hint, int Id = 0, bool HasCode = false, string Interview = "");
public sealed record Topic(string Name, string Lab, Lesson[] Lessons);
