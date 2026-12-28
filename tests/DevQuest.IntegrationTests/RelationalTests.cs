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
