using DevQuest.API.Model.Response;
using DevQuest.Entities;
using DevQuest.Repository.Interface;
using DevQuest.Service.Interfaces;
using DevQuest.Services.Practice;

namespace DevQuest.Services;

public sealed class PracticeService(IDraftRepository drafts, TimeProvider clock) : IPracticeService
{
    private static readonly SemaphoreSlim Slots = new(2);

    public async Task<Result<DraftResult>> GetDraftAsync(int moduleId, CancellationToken ct)
    {
        var draft = await LoadAvailableAsync(moduleId, forUpdate: false, ct);
        return draft.Map(data => new DraftResult(data.Code?.Text, data.Interview?.Text, data.Exercise?.Starter));
    }

    public async Task<Result> SaveDraftAsync(int moduleId, string? code, string? interview, CancellationToken ct)
    {
        var loaded = await LoadAvailableAsync(moduleId, forUpdate: true, ct);
        if (loaded.Error is Failure rejection) return Result.Fail(rejection);

        var draft = loaded.Value;
        var now = clock.GetUtcNow();

        if (code != null)
        {
            if (draft.Exercise is not { } exercise) return Result.Fail(Failure.EditorUnavailable);
            var submission = draft.Code ?? new CodeSubmission { UserId = draft.User.Id, ExerciseId = exercise.Id };
            submission.Text = code;
            submission.Updated = now;
            if (draft.Code == null) drafts.AddCode(submission);
        }

        if (interview != null)
        {
            var answer = draft.Interview ?? new InterviewAnswer { UserId = draft.User.Id, ModuleId = moduleId };
            answer.Text = interview;
            answer.Updated = now;
            if (draft.Interview == null) drafts.AddInterview(answer);
        }
        return Result.Success();
    }

    private async Task<Result<DraftState>> LoadAvailableAsync(int moduleId, bool forUpdate, CancellationToken ct)
    {
        var draft = await drafts.LoadAsync(moduleId, forUpdate, ct);
        if (!draft.ModuleExists || moduleId > draft.User.Passed)
            return Result<DraftState>.Fail(Failure.ModuleLocked);
        return Result<DraftState>.Success(draft);
    }

    public async Task<Result<Review>> EvaluateAsync(string mode, string code, CancellationToken ct)
    {
        if (!await Slots.WaitAsync(0, ct)) return Result<Review>.Fail(Failure.PracticeBusy);
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeout.CancelAfter(TimeSpan.FromSeconds(8));
        try
        {
            var review = mode == "review"
                ? SolidReview.Analyze(code, timeout.Token)
                : new Review([], PracticeCompiler.Compile(code, timeout.Token));
            return Result<Review>.Success(review);
        }
        finally { Slots.Release(); }
    }
}
