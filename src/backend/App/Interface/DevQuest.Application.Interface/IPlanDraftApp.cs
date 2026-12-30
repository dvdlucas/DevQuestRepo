using DevQuest.Entities;

namespace DevQuest.Application.Interface;

public interface IPlanDraftApp
{
    Task<PlanDraft[]> ListAsync(CancellationToken ct);
    Task<Result<PlanDraft>> CreateAsync(PlanContent content, CancellationToken ct);
    Task<Result<PlanDraft>> UpdateAsync(Guid id, int version, bool archived, PlanContent content, CancellationToken ct);
}
