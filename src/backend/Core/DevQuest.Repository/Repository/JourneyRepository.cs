using Dapper;
using DevQuest.Entities;
using DevQuest.Repository.Context;
using DevQuest.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace DevQuest.Repository.Repository;

public sealed class JourneyRepository(StudyDb db, XpPolicy? xp = null) : IJourneyRepository
{
    public async Task<JourneyState> LoadForUpdateAsync(CancellationToken ct)
    {
        var user = await db.Users.FromSqlRaw("SELECT * FROM dbo.Users WITH (UPDLOCK,HOLDLOCK)").SingleAsync(ct);
        var streak = await db.Streaks.SingleAsync(s => s.UserId == user.Id, ct);
        var ledger = await db.XpTransactions.Where(x => x.UserId == user.Id).OrderBy(x => x.Id)
            .Select(x => new Entry(x.Day, x.Label, x.Delta)).ToListAsync(ct);
        var shop = await db.Rewards.OrderBy(x => x.Id).Select(x => new Reward(x.Name, x.Price)).ToListAsync(ct);
        var journey = new Journey(user.Version, user.Passed, streak.Days, streak.Checked, ledger) { Shop = shop, Xp = xp ?? XpPolicy.Default };
        return new JourneyState(user, streak, journey);
    }

    public void AddAttempt(Attempt attempt) => db.AssessmentAttempts.Add(attempt);
    public void AddProgress(Progress progress) => db.UserModuleProgress.Add(progress);
    public void AddTransaction(XpTransaction transaction) => db.XpTransactions.Add(transaction);

    public async Task AddRedemptionAsync(Redemption redemption, XpTransaction debit, CancellationToken ct)
    {
        // SQL Server gera a chave do débito. A transação permanece aberta até o commit da UnitOfWork.
        db.XpTransactions.Add(debit);
        await db.SaveChangesAsync(ct);
        redemption.TransactionId = debit.Id;
        db.RewardRedemptions.Add(redemption);
    }

    public async Task<IReadOnlyList<Entry>> HistoryAsync(CancellationToken ct)
    {
        const string sql = "SELECT Day,Label,Delta FROM dbo.XpTransactions WHERE UserId=(SELECT Id FROM dbo.Users) ORDER BY Id DESC";
        var rows = await db.Database.GetDbConnection().QueryAsync<LedgerRow>(new CommandDefinition(sql, cancellationToken: ct));
        return rows.Select(x => new Entry(DateOnly.FromDateTime(x.Day), x.Label, x.Delta)).ToArray();
    }

    private sealed record LedgerRow(DateTime Day, string Label, int Delta);
}
