using DevQuest.Entities;

namespace DevQuest.Repository.Interface;

public interface IPlanDraftRepository
{
    Task<PlanDraftRecord[]> ListAsync(CancellationToken ct);
    Task<PlanDraftRecord?> LockAsync(Guid id, CancellationToken ct);
    void Add(PlanDraftRecord draft);
}
