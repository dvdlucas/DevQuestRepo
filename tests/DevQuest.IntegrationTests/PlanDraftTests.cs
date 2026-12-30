using System.Net;
using DevQuest.API.Model.Response;
using DevQuest.Repository.Seeds;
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

            await DatabaseSeed.Initialize(db);
            const string plans = "/api/v1/published-plans";
            const string journey = "/api/v1/journey";
            Assert.Equal(HttpStatusCode.Conflict, (await client.PostAsync($"{plans}/{draft.Id}/{saved.Version}", null)).StatusCode);

            var module = new PlanModule("SELECT", "Leia o guia", "Faça uma consulta", "", "", "Explique SELECT", "SELECT 1;",
                new("Qual comando consulta?", "SELECT", "DELETE", "Escreva o comando", "SELECT", ""));
            async Task<PublishedPlan> PublishAsync(int version, PlanModule lesson)
            {
                var edited = await client.PutAsJsonAsync(url, new
                {
                    Version = version, Content = new PlanContent("SQL", [new("Consultas", [lesson])]), Archived = false
                });
                edited.EnsureSuccessStatusCode();
                var snapshot = (await edited.Content.ReadFromJsonAsync<PlanDraft>())!;
                var endpoint = $"{plans}/{draft.Id}/{snapshot.Version}";
                var response = await client.PostAsync(endpoint, null);
                response.EnsureSuccessStatusCode();
                var plan = (await response.Content.ReadFromJsonAsync<PublishedPlan>())!;
                var repeated = await client.PostAsync(endpoint, null);
                Assert.Equal(plan, await repeated.Content.ReadFromJsonAsync<PublishedPlan>());
                Assert.False(plan.Active);
                return plan;
            }

            async Task<JourneyResponse> ActivateAsync(int planId)
            {
                Assert.Equal(HttpStatusCode.NoContent, (await client.PutAsync($"{plans}/{planId}/active", null)).StatusCode);
                return (await client.GetFromJsonAsync<JourneyResponse>(journey))!;
            }

            var original = await PublishAsync(saved.Version, module);
            var published = await ActivateAsync(original.Id);
            var lesson = Assert.Single(Assert.Single(published.Topics).Lessons);
            Assert.Equal("SELECT", lesson.Title);
            Assert.True(lesson.HasCode);
            var answer = await client.PostAsJsonAsync(journey + "/submit",
                new { published.Version, lesson.Id, Choice = "SELECT", Answer = "SELECT" });
            answer.EnsureSuccessStatusCode();
            Assert.Equal(1, (await answer.Content.ReadFromJsonAsync<JourneyResponse>())!.Passed);
            Assert.Equal(lesson.Id, (await db.AssessmentAttempts.SingleAsync()).ModuleId);
            Assert.Equal(100, (await ActivateAsync(1)).Balance);
            var revised = await PublishAsync(saved.Version + 1, module with { Name = "SELECT atualizado" });
            Assert.NotEqual(original.Id, revised.Id);
            var revisedJourney = await ActivateAsync(revised.Id);
            Assert.Equal(0, revisedJourney.Passed);
            Assert.NotEqual(lesson.Id, Assert.Single(Assert.Single(revisedJourney.Topics).Lessons).Id);
            var resumed = await ActivateAsync(original.Id);
            Assert.Equal(1, resumed.Passed);
            Assert.Equal(lesson, Assert.Single(Assert.Single(resumed.Topics).Lessons) with { Options = lesson.Options });
        }
        finally { await db.Database.EnsureDeletedAsync(); }
    }
}
