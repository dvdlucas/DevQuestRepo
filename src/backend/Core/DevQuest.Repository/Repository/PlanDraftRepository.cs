using DevQuest.Entities;
using DevQuest.Repository.Context;
using DevQuest.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace DevQuest.Repository.Repository;

public sealed class PlanDraftRepository(StudyDb db) : IPlanDraftRepository
{
    public Task<PlanDraftRecord[]> ListAsync(CancellationToken ct) =>
        db.Set<PlanDraftRecord>().AsNoTracking().OrderByDescending(d => d.UpdatedAt).ThenBy(d => d.Id).ToArrayAsync(ct);

    public Task<PlanDraftRecord?> LockAsync(Guid id, CancellationToken ct) =>
        db.Set<PlanDraftRecord>().FromSqlInterpolated($"SELECT * FROM dbo.PlanDrafts WITH (UPDLOCK,HOLDLOCK) WHERE Id = {id}")
            .SingleOrDefaultAsync(ct);

    public void Add(PlanDraftRecord draft) => db.Add(draft);
}
