using DevQuest.Entities;
using DevQuest.Application;
using DevQuest.Repository.Context;
using DevQuest.Repository.Interface;
using DevQuest.Repository.Repository;
using DevQuest.Repository.Seeds;
using DevQuest.Services;
using DevQuest.Services.Validator.Journey;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DevQuest.IntegrationTests;

public class RedemptionTests
{
    [Fact]
    public async Task FailureAfterDebitRollsBackAndAllowsRetryWithSameVersion()
    {
        var connection = new SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("DEVQUEST_TEST_SQL") ??
            @"Server=(localdb)\MSSQLLocalDB;Integrated Security=true;TrustServerCertificate=true")
        { InitialCatalog = "DevQuestTest_" + Guid.NewGuid().ToString("N"), Pooling = false };
        var options = new DbContextOptionsBuilder<StudyDb>().UseSqlServer(connection.ConnectionString).Options;
        await using var db = new StudyDb(options);
        try
        {
            await db.Database.MigrateAsync();
            await DatabaseSeed.Initialize(db);
            db.XpTransactions.Add(new DevQuest.Entities.XpTransaction
            {
                UserId = (await db.Users.SingleAsync()).Id,
                Delta = 400,
                Day = DateOnly.FromDateTime(DateTime.Today),
                Label = "Crédito de teste"
            });
            await db.SaveChangesAsync();

            JourneyApp CreateApp(ICourseRepository courses) => new(new UnitOfWork(db),
                new JourneyService(new JourneyRepository(db), courses, TimeProvider.System),
                new SubmitLessonValidator(), new RedeemRewardValidator());

            var failing = CreateApp(new UnavailableCatalog());
            await Assert.ThrowsAsync<IOException>(() => failing.RedeemAsync(new(0, 1), default));
            Assert.Equal(400, await db.XpTransactions.SumAsync(x => x.Delta));
            Assert.Equal(0, (await db.Users.SingleAsync()).Version);
            Assert.Empty(await db.RewardRedemptions.ToListAsync());

            var refused = await new UnitOfWork(db).ExecuteAsync(async () =>
            {
                var user = await db.Users.SingleAsync();
                user.Version = 42;
                await db.SaveChangesAsync();
                return Result.Fail(Failure.StaleVersion);
            }, default);
            Assert.False(refused.IsSuccess);
            Assert.Empty(db.ChangeTracker.Entries());
            Assert.Equal(0, (await db.Users.SingleAsync()).Version);

            var successful = CreateApp(new CourseRepository(db));
            var result = await successful.RedeemAsync(new(0, 1), default);
            Assert.Equal(0, result.Value.Balance);
            var redemption = await db.RewardRedemptions.SingleAsync();
            var debit = await db.XpTransactions.SingleAsync(x => x.Id == redemption.TransactionId);
            Assert.Equal(-400, debit.Delta);
        }
        finally { await db.Database.EnsureDeletedAsync(); }
    }

    private sealed class UnavailableCatalog : ICourseRepository
    {
        public Task<DevQuest.Entities.Topic[]> GetTopicsAsync(CancellationToken ct) =>
            throw new IOException("Catálogo indisponível após o lançamento do débito.");
    }
}
