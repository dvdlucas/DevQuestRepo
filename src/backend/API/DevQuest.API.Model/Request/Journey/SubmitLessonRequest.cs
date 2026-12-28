namespace DevQuest.API.Model.Request;
public sealed record SubmitLessonRequest(int Version, int Id, string Choice, string Answer);
