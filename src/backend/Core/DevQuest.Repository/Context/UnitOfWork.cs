using DevQuest.Repository.Interface;

namespace DevQuest.Repository.Context;

public sealed class UnitOfWork(StudyDb db) : IUnitOfWork
{
    public Task ExecuteAsync(Func<Task> work, CancellationToken ct) =>
        ExecuteAsync(async () =>
        {
            await work();
            return true;
        }, ct);

    public async Task<T> ExecuteAsync<T>(Func<Task<T>> work, CancellationToken ct)
    {
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        try
        {
            var result = await work();
            await db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
            return result;
        }
        catch
        {
            // O descarte da transação desfaz o SQL. Descarte também as alterações em memória.
            db.ChangeTracker.Clear();
            throw;
        }
    }
}
