using System.Net;
using System.Net.Http.Json;
using DevQuest.API;
using DevQuest.Entities;
using DevQuest.Repository.Context;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace DevQuest.IntegrationTests;

public sealed class PlanDraftTests
{
    [Fact]
    public async Task DraftRoundTripProtectsOrderAndRejectsStaleEdits()
    {
        var sql = new SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("DEVQUEST_TEST_SQL") ??
            @"Server=(localdb)\MSSQLLocalDB;Integrated Security=true;TrustServerCertificate=true")
        { InitialCatalog = "DevQuestTest_" + Guid.NewGuid().ToString("N"), Pooling = false };
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            ApplicationName = typeof(ApiHost).Assembly.GetName().Name
        });
        builder.WebHost.UseTestServer();
        builder.Configuration["DEVQUEST_SQL"] = sql.ConnectionString;
        await using var host = ApiHost.Build(builder);
        await using var scope = host.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<StudyDb>();
        try
        {
            await db.Database.MigrateAsync();
            await host.StartAsync();
            using var client = host.GetTestClient();
            const string route = "/api/v1/plan-drafts";
            var content = new PlanContent("Entrevistas", [new("Dia 1", []), new("Dia 2", [])]);
            Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsJsonAsync(route, content with { Name = "  " })).StatusCode);
            var response = await client.PostAsJsonAsync(route, content);
            response.EnsureSuccessStatusCode();
            var draft = (await response.Content.ReadFromJsonAsync<PlanDraft>())!;
            var url = $"{route}/{draft.Id}";
            var reordered = content with { Days = content.Days.Reverse().ToArray() };
            Assert.Equal(HttpStatusCode.OK, (await client.PutAsJsonAsync(url, new
            {
                draft.Version, Content = reordered, Archived = true
            })).StatusCode);
            Assert.Equal(HttpStatusCode.Conflict, (await client.PutAsJsonAsync(url, new
            {
                draft.Version, Content = content, Archived = false
            })).StatusCode);
            var saved = Assert.Single((await client.GetFromJsonAsync<PlanDraft[]>(route))!);
            Assert.True(saved.Archived);
            Assert.Equal(new[] { "Dia 2", "Dia 1" }, saved.Content.Days.Select(day => day.Name));
            Assert.Empty(await db.StudyPlans.ToListAsync());
            Assert.Empty(await db.XpTransactions.ToListAsync());
        }
        finally { await db.Database.EnsureDeletedAsync(); }
    }
}
