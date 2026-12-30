namespace DevQuest.Entities;

public sealed class PlanDraftRecord : AuditedEntity
{
    public Guid Id { get; init; }
    public int Version { get; private set; }
    public bool Archived { get; private set; }
    public string ContentJson { get; private set; } = "{}";

    public Result Update(int version, bool archived, string contentJson)
    {
        if (Version != version) return Result.Fail(Failure.StaleVersion);
        Version++;
        Archived = archived;
        ContentJson = contentJson;
        return Result.Success();
    }
}
