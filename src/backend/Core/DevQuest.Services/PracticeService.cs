using DevQuest.API.Model.Response;
using DevQuest.Entities;
using DevQuest.Repository.Interface;
using DevQuest.Service.Interfaces;
using DevQuest.Services.Practice;

namespace DevQuest.Services;

public sealed class PracticeService(IDraftRepository drafts, TimeProvider clock) : IPracticeService
{
    private static readonly SemaphoreSlim Slots = new(2);

    public async Task<DraftResult> GetDraftAsync(int moduleId, CancellationToken ct)
    {
        var draft = await LoadAvailableAsync(moduleId, forUpdate: false, ct);
        return new DraftResult(draft.Code?.Text, draft.Interview?.Text, draft.Exercise?.Starter);
    }

    public async Task SaveDraftAsync(int moduleId, string? code, string? interview, CancellationToken ct)
    {
        var draft = await LoadAvailableAsync(moduleId, forUpdate: true, ct);
        var now = clock.GetUtcNow();

        if (code != null)
        {
            var exercise = draft.Exercise ?? throw new Rule("Não há editor neste módulo.");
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
    }

    private async Task<DraftState> LoadAvailableAsync(int moduleId, bool forUpdate, CancellationToken ct)
    {
        var draft = await drafts.LoadAsync(moduleId, forUpdate, ct);
        if (!draft.ModuleExists || moduleId > draft.User.Passed)
            throw new Rule("Módulo indisponível.");
        return draft;
    }

    public async Task<Review> EvaluateAsync(string mode, string code, CancellationToken ct)
    {
        if (!await Slots.WaitAsync(0, ct)) throw new PracticeBusyException();
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeout.CancelAfter(TimeSpan.FromSeconds(8));
        try
        {
            return mode == "review"
                ? SolidReview.Analyze(code, timeout.Token)
                : new Review([], PracticeCompiler.Compile(code, timeout.Token));
        }
        finally { Slots.Release(); }
    }
}

public sealed class PracticeBusyException : Exception;
