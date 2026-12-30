using DevQuest.Entities;

namespace DevQuest.Repository.Interface;

public interface IPublishedPlanRepository
{
    Task<User> LockUserAsync(CancellationToken ct);
    Task<PublishedPlan[]> ListAsync(CancellationToken ct);
    Task<StudyPlan?> FindAsync(int id, CancellationToken ct);
    Task<int?> FindVersionAsync(Guid draftId, int version, CancellationToken ct);
    Task<int> AddAsync(Guid draftId, int version, PlanContent content, CancellationToken ct);
    Task<int> CountPassedAsync(int userId, int planId, CancellationToken ct);
}
