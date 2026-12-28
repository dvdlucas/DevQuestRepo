namespace DevQuest.API.Model.Response;
public sealed record Criterion(string Title, bool Passed, string Hint);
public sealed record Issue(int Line, string Message);
public sealed record Review(Criterion[] Checks, Issue[] Errors);
public sealed record DraftResponse(string? Code, string? Interview, string? Starter);
