using DevQuest.Entities;
namespace DevQuest.API.Model.Response;
public sealed record LessonResponse(string Title, string Guide, string Task, string Video, string Doc, string Question, string[] Options, string Prompt, string Hint, int Id, bool HasCode, string Interview);
public sealed record TopicResponse(string Name, string Lab, LessonResponse[] Lessons);
public sealed record JourneyResponse(int Version, int Passed, int Streak, int Balance, IReadOnlyList<Entry> Entries, int Today, bool Rest, bool[]? Result, IReadOnlyList<Reward> Shop, TopicResponse[] Topics, XpPolicy Xp);
