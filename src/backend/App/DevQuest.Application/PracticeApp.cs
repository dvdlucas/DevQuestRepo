using DevQuest.Entities;
using DevQuest.API.Model.Request;
using DevQuest.API.Model.Response;
using DevQuest.Application.Interface;
using DevQuest.Repository.Interface;
using DevQuest.Service.Interfaces;
using FluentValidation;

namespace DevQuest.Application;

public sealed class PracticeApp(
    IPracticeService service,
    IUnitOfWork unit,
    IValidator<SaveDraftRequest> saveValidator,
    IValidator<AnalyzeCodeRequest> analyzeValidator) : IPracticeApp
{
    public async Task<Result<Review>> EvaluateAsync(string mode, AnalyzeCodeRequest request, CancellationToken ct)
    {
        if (!(await analyzeValidator.ValidateAsync(request, ct)).IsValid)
            return Result<Review>.Fail(Failure.InvalidInput);

        return await service.EvaluateAsync(mode, request.Code, ct);
    }

    public async Task<Result<DraftResponse>> GetDraftAsync(int id, CancellationToken ct)
    {
        var draft = await service.GetDraftAsync(id, ct);
        return draft.Map(data => new DraftResponse(data.Code, data.Interview, data.Starter));
    }

    public async Task<Result> SaveDraftAsync(int id, SaveDraftRequest request, CancellationToken ct)
    {
        if (!(await saveValidator.ValidateAsync(request, ct)).IsValid)
            return Result.Fail(Failure.InvalidInput);

        return await unit.ExecuteAsync(() => service.SaveDraftAsync(id, request.Code, request.Interview, ct), ct);
    }
}
