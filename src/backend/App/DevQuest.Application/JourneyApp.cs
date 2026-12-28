using DevQuest.API.Model.Request;
using DevQuest.API.Model.Response;
using DevQuest.Application.Interface;
using DevQuest.Entities;
using DevQuest.Repository.Interface;
using DevQuest.Service.Interfaces;
using FluentValidation;

namespace DevQuest.Application;

public sealed class JourneyApp(
    IUnitOfWork unit,
    IJourneyService service,
    IValidator<SubmitLessonRequest> submission,
    IValidator<RedeemRewardRequest> redemption) : IJourneyApp
{
    public Task<IReadOnlyList<Entry>> HistoryAsync(CancellationToken ct) =>
        service.HistoryAsync(ct);

    public Task<JourneyResponse> GetAsync(CancellationToken ct) =>
        ExecuteAsync(() => service.OpenAsync(ct), ct);

    public async Task<JourneyResponse> SubmitAsync(SubmitLessonRequest request, CancellationToken ct)
    {
        await submission.ValidateAndThrowAsync(request, ct);
        return await ExecuteAsync(() => service.SubmitAsync(
            request.Version, request.Id, request.Choice, request.Answer, ct), ct);
    }

    public async Task<JourneyResponse> RedeemAsync(RedeemRewardRequest request, CancellationToken ct)
    {
        await redemption.ValidateAndThrowAsync(request, ct);
        return await ExecuteAsync(() => service.RedeemAsync(request.Version, request.Id, ct), ct);
    }

    private async Task<JourneyResponse> ExecuteAsync(Func<Task<JourneyResult>> action, CancellationToken ct)
    {
        var result = await unit.ExecuteAsync(action, ct);
        return JourneyMapper.ToResponse(result.Journey, result.Topics, result.Day, result.Answers);
    }
}
