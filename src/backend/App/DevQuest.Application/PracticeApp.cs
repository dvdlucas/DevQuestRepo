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
    public async Task<Review> EvaluateAsync(string mode, AnalyzeCodeRequest request, CancellationToken ct)
    {
        await analyzeValidator.ValidateAndThrowAsync(request, ct);
        return await service.EvaluateAsync(mode, request.Code, ct);
    }

    public async Task<DraftResponse> GetDraftAsync(int id, CancellationToken ct)
    {
        var draft = await service.GetDraftAsync(id, ct);
        return new DraftResponse(draft.Code, draft.Interview, draft.Starter);
    }

    public async Task SaveDraftAsync(int id, SaveDraftRequest request, CancellationToken ct)
    {
        await saveValidator.ValidateAndThrowAsync(request, ct);
        await unit.ExecuteAsync(() => service.SaveDraftAsync(id, request.Code, request.Interview, ct), ct);
    }
}
