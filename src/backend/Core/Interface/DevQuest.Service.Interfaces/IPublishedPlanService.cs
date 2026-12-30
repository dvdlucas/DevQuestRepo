using DevQuest.Entities;

namespace DevQuest.Service.Interfaces;

public interface IPublishedPlanService
{
    Task<PublishedPlan[]> ListAsync(CancellationToken ct);
    Task<Result<PublishedPlan>> PublishAsync(Guid id, int version, CancellationToken ct);
    Task<Result> ActivateAsync(int id, CancellationToken ct);
}
