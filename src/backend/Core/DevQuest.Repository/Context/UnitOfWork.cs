using DevQuest.Entities;
using DevQuest.Repository.Interface;

namespace DevQuest.Repository.Context;

public sealed class UnitOfWork(StudyDb db) : IUnitOfWork
{
    public async Task<T> ExecuteAsync<T>(Func<Task<T>> work, CancellationToken ct) where T : Result
    {
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var committed = false;
        try
        {
            var result = await work();
            if (!result.IsSuccess) return result;

            await db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
            committed = true;
            return result;
        }
        finally
        {
            // O descarte da transação sem commit reverte o SQL, inclusive gravações intermediárias.
            if (!committed) db.ChangeTracker.Clear();
        }
    }
}
