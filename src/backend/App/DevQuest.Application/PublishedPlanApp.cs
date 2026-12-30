using DevQuest.Application.Interface;
using DevQuest.Entities;
using DevQuest.Repository.Interface;
using DevQuest.Service.Interfaces;

namespace DevQuest.Application;

public sealed class PublishedPlanApp(IPublishedPlanService service, IUnitOfWork unit) : IPublishedPlanApp
{
    public Task<PublishedPlan[]> ListAsync(CancellationToken ct) => service.ListAsync(ct);
    public Task<Result<PublishedPlan>> PublishAsync(Guid id, int version, CancellationToken ct) =>
        unit.ExecuteAsync(() => service.PublishAsync(id, version, ct), ct);
    public Task<Result> ActivateAsync(int id, CancellationToken ct) =>
        unit.ExecuteAsync(() => service.ActivateAsync(id, ct), ct);
}
