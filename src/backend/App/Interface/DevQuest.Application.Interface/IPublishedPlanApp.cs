using DevQuest.Entities;

namespace DevQuest.Application.Interface;

public interface IPublishedPlanApp
{
    Task<PublishedPlan[]> ListAsync(CancellationToken ct);
    Task<Result<PublishedPlan>> PublishAsync(Guid id, int version, CancellationToken ct);
    Task<Result> ActivateAsync(int id, CancellationToken ct);
}
