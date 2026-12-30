using DevQuest.Entities;

namespace DevQuest.Service.Interfaces;

public interface IPlanDraftService
{
    Task<PlanDraft[]> ListAsync(CancellationToken ct);
    Result<PlanDraft> Create(PlanContent content);
    Task<Result<PlanDraft>> UpdateAsync(Guid id, int version, bool archived, PlanContent content, CancellationToken ct);
}
