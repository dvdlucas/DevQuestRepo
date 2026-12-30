using DevQuest.Entities;
using DevQuest.API.Model.Response;
namespace DevQuest.Application;

internal static class JourneyMapper
{
    public static JourneyResponse ToResponse(Journey j, Topic[] topics, DateOnly day, bool[]? result) =>
        new(j.Version, j.Passed, j.Streak, j.Balance, j.Entries, j.Today(day), j.Rest(day), result, j.Shop,
            topics.Select(t => new TopicResponse(t.Name, t.Lab, t.Lessons.Select(l =>
                new LessonResponse(l.Title, l.Guide, l.Task, l.Video, l.Doc, l.Question,
                    l.Options.OrderBy(_ => Random.Shared.Next()).ToArray(), l.Prompt, l.Hint, l.Id, l.HasCode, l.Interview)).ToArray())).ToArray(), j.Xp);
}
