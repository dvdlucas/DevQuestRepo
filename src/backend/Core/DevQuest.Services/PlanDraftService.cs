using System.Text.Json;
using DevQuest.Entities;
using DevQuest.Repository.Interface;
using DevQuest.Service.Interfaces;

namespace DevQuest.Services;

public sealed class PlanDraftService(IPlanDraftRepository repository) : IPlanDraftService
{
    public async Task<PlanDraft[]> ListAsync(CancellationToken ct) =>
        (await repository.ListAsync(ct)).Select(d => Map(d, JsonSerializer.Deserialize<PlanContent>(d.ContentJson)!)).ToArray();

    public Result<PlanDraft> Create(PlanContent content)
    {
        var draft = new PlanDraftRecord { Id = Guid.NewGuid() };
        return Save(draft, 0, false, content, create: true);
    }

    public async Task<Result<PlanDraft>> UpdateAsync(Guid id, int version, bool archived, PlanContent content, CancellationToken ct)
    {
        var draft = await repository.LockAsync(id, ct);
        return draft is null ? Result<PlanDraft>.Fail(Failure.DraftNotFound) : Save(draft, version, archived, content, create: false);
    }

    private Result<PlanDraft> Save(PlanDraftRecord draft, int version, bool archived, PlanContent content, bool create)
    {
        content = content with { Name = content.Name.Trim() };
        var result = draft.Update(version, archived, JsonSerializer.Serialize(content));
        if (result.Error is Failure failure) return Result<PlanDraft>.Fail(failure);
        if (create) repository.Add(draft);
        return Result<PlanDraft>.Success(Map(draft, content));
    }

    private static PlanDraft Map(PlanDraftRecord draft, PlanContent content) =>
        new(draft.Id, draft.Version, draft.Archived, content);
}
