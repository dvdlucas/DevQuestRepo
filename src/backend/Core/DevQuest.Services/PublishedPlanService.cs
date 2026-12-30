using System.Text.Json;
using DevQuest.Entities;
using DevQuest.Repository.Interface;
using DevQuest.Service.Interfaces;

namespace DevQuest.Services;

public sealed class PublishedPlanService(IPublishedPlanRepository plans, IPlanDraftRepository drafts) : IPublishedPlanService
{
    public Task<PublishedPlan[]> ListAsync(CancellationToken ct) => plans.ListAsync(ct);

    public async Task<Result<PublishedPlan>> PublishAsync(Guid id, int version, CancellationToken ct)
    {
        var user = await plans.LockUserAsync(ct);
        var draft = await drafts.LockAsync(id, ct);
        if (draft is null) return Result<PublishedPlan>.Fail(Failure.DraftNotFound);
        if (draft.Version != version) return Result<PublishedPlan>.Fail(Failure.StaleVersion);
        if (draft.Archived) return Result<PublishedPlan>.Fail(Failure.PlanIncomplete);

        var content = JsonSerializer.Deserialize<PlanContent>(draft.ContentJson)!;
        if (content.Days.Length == 0 || content.Days.Any(day =>
            string.IsNullOrWhiteSpace(day.Name) || day.Modules.Length == 0 || day.Modules.Any(module => !Ready(module))))
            return Result<PublishedPlan>.Fail(Failure.PlanIncomplete);

        var planId = await plans.FindVersionAsync(id, version, ct) ?? await plans.AddAsync(id, version, content, ct);
        return Result<PublishedPlan>.Success(new(planId, content.Name, version, user.ActivePlanId == planId));
    }

    public async Task<Result> ActivateAsync(int id, CancellationToken ct)
    {
        var user = await plans.LockUserAsync(ct);
        if (user.ActivePlanId == id) return Result.Success();
        if (await plans.FindAsync(id, ct) is null) return Result.Fail(Failure.DraftNotFound);
        user.Passed = await plans.CountPassedAsync(user.Id, id, ct);
        user.ActivePlanId = id;
        user.Version++;
        return Result.Success();
    }

    private static bool Ready(PlanModule module) =>
        !string.IsNullOrWhiteSpace(module.Name) && !string.IsNullOrWhiteSpace(module.Guide) &&
        !string.IsNullOrWhiteSpace(module.Task) && module.Quiz is { } quiz &&
        new[] { quiz.Question, quiz.Correct, quiz.Incorrect, quiz.Prompt, quiz.Answer }
            .All(value => !string.IsNullOrWhiteSpace(value)) &&
        !string.Equals(quiz.Correct.Trim(), quiz.Incorrect.Trim(), StringComparison.OrdinalIgnoreCase);
}
