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

    public Task<Result<JourneyResponse>> GetAsync(CancellationToken ct) =>
        ExecuteAsync(() => service.OpenAsync(ct), ct);

    public async Task<Result<JourneyResponse>> SubmitAsync(SubmitLessonRequest request, CancellationToken ct)
    {
        if (!(await submission.ValidateAsync(request, ct)).IsValid)
            return Result<JourneyResponse>.Fail(Failure.InvalidInput);

        return await ExecuteAsync(() => service.SubmitAsync(
            request.Version, request.Id, request.Choice, request.Answer, ct), ct);
    }

    public async Task<Result<JourneyResponse>> RedeemAsync(RedeemRewardRequest request, CancellationToken ct)
    {
        if (!(await redemption.ValidateAsync(request, ct)).IsValid)
            return Result<JourneyResponse>.Fail(Failure.InvalidInput);

        return await ExecuteAsync(() => service.RedeemAsync(request.Version, request.Id, ct), ct);
    }

    private async Task<Result<JourneyResponse>> ExecuteAsync(Func<Task<Result<JourneyResult>>> action, CancellationToken ct)
    {
        var result = await unit.ExecuteAsync(action, ct);
        return result.Map(data => JourneyMapper.ToResponse(data.Journey, data.Topics, data.Day, data.Answers));
    }
}
