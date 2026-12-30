using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using DevQuest.API;
using DevQuest.API.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using DevQuest.Repository.Context;
using DevQuest.Repository.Seeds;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace DevQuest.IntegrationTests;

public class ApiContractTests
{
    [Fact]
    public void DatabaseSelectionHonorsLegacyOverrideAndRejectsMissingValues()
    {
        var config = new ConfigurationManager();
        Assert.Throws<InvalidOperationException>(() => config.ResolveDatabase());
        config["ConnectionStrings:DefaultConnection"] = "default";
        config["DEVQUEST_SQL"] = " ";
        Assert.Equal("default", config.ResolveDatabase());
        config["DEVQUEST_SQL"] = "override";
        Assert.Equal("override", config.ResolveDatabase());
    }

    [Theory]
    [InlineData("Development", HttpStatusCode.OK)]
    [InlineData("Production", HttpStatusCode.NotFound)]
    public async Task OnlyDevelopmentExposesOpenApi(string environment, HttpStatusCode expected)
    {
        await using var app = CreateHost(environment);
        await app.StartAsync();
        using var client = app.GetTestClient();
        Assert.Equal(expected, (await client.GetAsync("/swagger/index.html")).StatusCode);
        var document = await client.GetAsync("/swagger/v1/swagger.json");
        Assert.Equal(expected, document.StatusCode);
        if (expected != HttpStatusCode.OK) return;

        var json = await document.Content.ReadFromJsonAsync<JsonElement>();
        var paths = json.GetProperty("paths");
        Assert.All(paths.EnumerateObject(), p => Assert.StartsWith("/api/v1/", p.Name));
        Assert.True(paths.GetProperty("/api/v1/journey").GetProperty("get").GetProperty("responses").TryGetProperty("200", out _));
        Assert.True(paths.GetProperty("/api/v1/plan-drafts").TryGetProperty("post", out _));
        Assert.True(paths.GetProperty("/api/v1/plan-drafts/{id}").TryGetProperty("put", out _));
        Assert.True(paths.GetProperty("/api/v1/published-plans/{id}/active").TryGetProperty("put", out _));
        Assert.Equal(13, paths.EnumerateObject().Sum(p => p.Value.EnumerateObject().Count()));
        Assert.True(paths.GetProperty("/api/v1/journey/submit").GetProperty("post")
            .GetProperty("responses").TryGetProperty("400", out _));
    }

    [Fact]
    public async Task InvalidRequestsHaveConsistentErrors()
    {
        await using var app = CreateHost("Development");
        await app.StartAsync();
        using var client = app.GetTestClient();
        foreach (var path in new[] { "/api/v1/journey/submit", "/api/submit" })
        {
            foreach (var payload in new object[] { new { }, new { version = 0, id = 0, choice = "A", answer = " " } })
            {
                var response = await client.PostAsJsonAsync(path, payload);
                Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
                var error = await response.Content.ReadFromJsonAsync<JsonElement>();
                Assert.Equal("validation_error", error.GetProperty("code").GetString());
                Assert.False(string.IsNullOrEmpty(error.GetProperty("error").GetString()));
                Assert.False(string.IsNullOrEmpty(error.GetProperty("traceId").GetString()));
            }
        }
    }

    [Fact]
    public async Task ErrorHandlerProtectsPrivateDetails()
    {
        await using var app = CreateHost("Development");
        app.MapGet("/api/fault", () => Task.FromException<string>(
            new InvalidOperationException("valor-confidencial")));
        await app.StartAsync();
        using var client = app.GetTestClient();
        var response = await client.GetAsync("/api/fault");
        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain("valor-confidencial", body);
        var error = JsonSerializer.Deserialize<JsonElement>(body);
        Assert.Equal("internal_error", error.GetProperty("code").GetString());
        Assert.False(string.IsNullOrWhiteSpace(error.GetProperty("traceId").GetString()));
    }

    [Fact]
    public async Task BusinessRefusalsKeepTheAngularContract()
    {
        var sql = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(
            Environment.GetEnvironmentVariable("DEVQUEST_TEST_SQL") ??
            @"Server=(localdb)\MSSQLLocalDB;Integrated Security=true;TrustServerCertificate=true")
        { InitialCatalog = "DevQuestTest_" + Guid.NewGuid().ToString("N"), Pooling = false };
        await using var app = CreateHost("Development", sql.ConnectionString);
        await using var scope = app.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<StudyDb>();
        try
        {
            await db.Database.MigrateAsync();
            await DatabaseSeed.Initialize(db);
            await app.StartAsync();
            using var client = app.GetTestClient();
            var state = await client.GetFromJsonAsync<JsonElement>("/api/v1/journey");
            Assert.Equal(125, state.GetProperty("xp").GetProperty("module").GetInt32());
            foreach (var path in new[] { "/api/v1/journey/redeem", "/api/buy" })
            {
                var response = await client.PostAsJsonAsync(path, new { version = 0, id = 1 });
                await AssertConflict(response, "Saldo insuficiente.");
            }
            await AssertConflict(await client.PostAsJsonAsync("/api/buy", new { version = 1, id = 1 }),
                "Dados alterados. Atualize e tente novamente.");
            await AssertConflict(await client.GetAsync("/api/v1/practice/drafts/1"),
                "Módulo indisponível. Confira a trilha.");
            Assert.Empty(await db.XpTransactions.ToListAsync());
            Assert.Empty(await db.RewardRedemptions.ToListAsync());
        }
        finally { await db.Database.EnsureDeletedAsync(); }
    }

    private static async Task AssertConflict(HttpResponseMessage response, string message)
    {
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var error = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("business_rule", error.GetProperty("code").GetString());
        Assert.Equal(message, error.GetProperty("error").GetString());
        Assert.False(string.IsNullOrWhiteSpace(error.GetProperty("traceId").GetString()));
    }

    private static WebApplication CreateHost(string environment, string? connection = null)
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            ApplicationName = typeof(ApiHost).Assembly.GetName().Name,
            EnvironmentName = environment
        });
        builder.WebHost.UseTestServer();
        builder.Configuration["DEVQUEST_SQL"] = connection ?? "Server=127.0.0.1,1;Database=NeverConnect;Connect Timeout=1";
        builder.Configuration["Xp:Module"] = "125";
        return ApiHost.Build(builder);
    }
}
