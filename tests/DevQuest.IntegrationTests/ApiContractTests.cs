using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using DevQuest.API;
using DevQuest.API.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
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
        Assert.Equal(7, paths.EnumerateObject().Sum(p => p.Value.EnumerateObject().Count()));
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

    [Theory]
    [InlineData("conflict", HttpStatusCode.Conflict, "business_rule")]
    [InlineData("failure", HttpStatusCode.InternalServerError, "internal_error")]
    public async Task ErrorHandlerProtectsPrivateDetails(string scenario, HttpStatusCode status, string code)
    {
        await using var app = CreateHost("Development");
        app.MapGet("/api/fault/{scenario}", (string scenario) => Task.FromException<string>(
            scenario == "conflict" ? new DevQuest.Entities.Rule("Versão anterior.") :
                new InvalidOperationException("valor-confidencial")));
        await app.StartAsync();
        using var client = app.GetTestClient();
        var response = await client.GetAsync("/api/fault/" + scenario);
        Assert.Equal(status, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain("valor-confidencial", body);
        var error = JsonSerializer.Deserialize<JsonElement>(body);
        Assert.Equal(code, error.GetProperty("code").GetString());
        Assert.False(string.IsNullOrWhiteSpace(error.GetProperty("traceId").GetString()));
    }

    private static WebApplication CreateHost(string environment)
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            ApplicationName = typeof(ApiHost).Assembly.GetName().Name,
            EnvironmentName = environment
        });
        builder.WebHost.UseTestServer();
        builder.Configuration["DEVQUEST_SQL"] = "Server=127.0.0.1,1;Database=NeverConnect;Connect Timeout=1";
        return ApiHost.Build(builder);
    }
}
