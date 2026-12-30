using DevQuest.Application.Interface;
using DevQuest.Entities;
using DevQuest.Repository.Interface;
using DevQuest.Service.Interfaces;
using FluentValidation;

namespace DevQuest.Application;

public sealed class PlanDraftApp(IPlanDraftService service, IUnitOfWork unit, IValidator<PlanContent> validator) : IPlanDraftApp
{
    public Task<PlanDraft[]> ListAsync(CancellationToken ct) => service.ListAsync(ct);

    public async Task<Result<PlanDraft>> CreateAsync(PlanContent content, CancellationToken ct)
    {
        if (!(await validator.ValidateAsync(content, ct)).IsValid) return Result<PlanDraft>.Fail(Failure.InvalidInput);
        return await unit.ExecuteAsync(() => Task.FromResult(service.Create(content)), ct);
    }

    public async Task<Result<PlanDraft>> UpdateAsync(Guid id, int version, bool archived, PlanContent content, CancellationToken ct)
    {
        if (version < 1 || !(await validator.ValidateAsync(content, ct)).IsValid)
            return Result<PlanDraft>.Fail(Failure.InvalidInput);
        return await unit.ExecuteAsync(() => service.UpdateAsync(id, version, archived, content, ct), ct);
    }
}
