using DevQuest.Entities;

namespace DevQuest.Repository.Interface;

public interface IDraftRepository
{
    Task<DraftState> LoadAsync(int moduleId, bool forUpdate, CancellationToken ct);
    void AddCode(CodeSubmission code);
    void AddInterview(InterviewAnswer answer);
}

public sealed record DraftState(
    User User, bool ModuleAvailable, CodeExercise? Exercise, CodeSubmission? Code, InterviewAnswer? Interview);
