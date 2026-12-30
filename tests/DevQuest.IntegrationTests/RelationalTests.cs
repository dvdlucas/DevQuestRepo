using DevQuest.Repository.Context;
using DevQuest.Repository.Repository;
using DevQuest.Repository.Seeds;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using Xunit;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Dapper;

namespace DevQuest.IntegrationTests;

public class RelationalTests
{
    [Fact]
    public async Task UpgradePreservesDraftDatesAndAuditsOnlyChanges()
    {
        var connection = new SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("DEVQUEST_TEST_SQL") ??
            @"Server=(localdb)\MSSQLLocalDB;Integrated Security=true;TrustServerCertificate=true")
        { InitialCatalog = "DevQuestTest_" + Guid.NewGuid().ToString("N"), Pooling = false };
        var options = new DbContextOptionsBuilder<StudyDb>().UseSqlServer(connection.ConnectionString).Options;
        await using var db = new StudyDb(options);
        try
        {
            await db.GetService<IMigrator>().MigrateAsync("20261227184011_RelationalStudy");
            await db.Database.ExecuteSqlRawAsync("""
                INSERT Users (Id, Version, Passed) VALUES (1, 3, 2);
                INSERT StudyPlans (Id, Name) VALUES (1, 'Plano');
                INSERT StudyDays (Id, PlanId, Name, Lab) VALUES (1, 1, 'Dia', '');
                INSERT Modules (Id, DayId, Title, Guide, Task) VALUES (1, 1, 'SQL', '', '');
                INSERT InterviewAnswers (UserId, ModuleId, [Text], Updated)
                VALUES (1, 1, 'original', '2026-01-01T00:00:00+00:00');
                """);
            await db.Database.MigrateAsync();
            var draft = await db.InterviewAnswers.SingleAsync();
            Assert.Null(draft.CreatedAt);
            Assert.Equal("original", draft.Text);
            var previous = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
            Assert.Equal(previous, draft.UpdatedAt);
            Assert.Equal(0, await db.SaveChangesAsync());
            draft.Text = "editado";
            await db.SaveChangesAsync();
            await db.Entry(draft).ReloadAsync();
            Assert.Null(draft.CreatedAt);
            Assert.True(draft.UpdatedAt > previous);
            Assert.Equal(TimeSpan.Zero, draft.UpdatedAt.Value.Offset);
            Assert.Null((await db.Users.SingleAsync()).UpdatedAt);
        }
        finally { await db.Database.EnsureDeletedAsync(); }
    }

    [Fact]
    public async Task LegacyProgressIsImportedExactlyOnce()
    {
        var connection = new SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("DEVQUEST_TEST_SQL") ??
            @"Server=(localdb)\MSSQLLocalDB;Integrated Security=true;TrustServerCertificate=true")
        { InitialCatalog = "DevQuestTest_" + Guid.NewGuid().ToString("N"), Pooling = false };
        var options = new DbContextOptionsBuilder<StudyDb>().UseSqlServer(connection.ConnectionString).Options;
        await using var db = new StudyDb(options);
        try
        {
            var migrator = db.GetService<IMigrator>();
            await migrator.MigrateAsync("20261224212826_AdoptJourney");
            const string json = """{"Version":5,"Passed":4,"Streak":1,"Checked":"2026-01-01","Entries":[{"Day":"2026-01-01","Label":"A","Delta":100},{"Day":"2026-01-01","Label":"B","Delta":100},{"Day":"2026-01-01","Label":"C","Delta":100},{"Day":"2026-01-01","Label":"D","Delta":100},{"Day":"2026-01-01","Label":"Pedir um lanche","Delta":-400}]}""";
            await db.Database.GetDbConnection().ExecuteAsync("UPDATE dbo.Journey SET StateJson=@json WHERE Id=1", new { json });
            await db.Database.MigrateAsync();
            await DatabaseSeed.Initialize(db);
            await DatabaseSeed.Initialize(db);
            var module = await db.Modules.FirstAsync();
            Assert.NotNull(module.CreatedAt);
            Assert.Equal(module.CreatedAt, module.UpdatedAt);
            var created = module.CreatedAt;
            module.Title += "!";
            db.SaveChanges();
            await db.Entry(module).ReloadAsync();
            Assert.Equal(created, module.CreatedAt);
            Assert.True(module.UpdatedAt > created);
            Assert.Equal(18, await db.Modules.CountAsync());
            Assert.Equal(4, await db.UserModuleProgress.CountAsync());
            Assert.Equal(1, await db.RewardRedemptions.CountAsync());
            Assert.Equal(5, await db.XpTransactions.CountAsync());
            Assert.Equal(5, (await db.Users.SingleAsync()).Version);
            Assert.Equal(0, await db.XpTransactions.SumAsync(x => x.Delta));
            Assert.Equal("Pedir um lanche", (await new JourneyRepository(db).HistoryAsync(default)).First().Label);
        }
        finally { await db.Database.EnsureDeletedAsync(); }
    }
}
