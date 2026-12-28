using DevQuest.Application;
using DevQuest.API.Model.Request;
using DevQuest.Entities;
using DevQuest.Repository.Context;
using DevQuest.Repository.Repository;
using DevQuest.Repository.Seeds;
using DevQuest.Services;
using DevQuest.Services.Validator.Journey;
using DevQuest.Services.Validator.Practice;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DevQuest.IntegrationTests;

public class SubmissionTests
{
    [Fact]
    public async Task ConcurrentSubmissionsOnlyCreditOnceAndDraftsSurviveNewContext()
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
            var lesson = (await new CourseRepository(db).GetTopicsAsync(default))[0].Lessons[0];

            async Task<bool> Submit(string answer)
            {
                await using var context = new StudyDb(options);
                var service = new JourneyService(new JourneyRepository(context), new CourseRepository(context), TimeProvider.System);
                var app = new JourneyApp(new UnitOfWork(context), service, new SubmitLessonValidator(), new RedeemRewardValidator());
                var request = new SubmitLessonRequest(0, 0, lesson.Options[0], answer);
                try
                {
                    var response = await app.SubmitAsync(request, default);
                    return response.Result!.All(x => x);
                }
                catch (Rule) { return false; }
            }

            Assert.False(await Submit("resposta errada"));
            var results = await Task.WhenAll(Submit(lesson.Answers[0]), Submit(lesson.Answers[0]));
            Assert.Single(results, x => x);
            Assert.Equal(100, await db.XpTransactions.SumAsync(x => x.Delta));
            Assert.Equal(2, await db.AssessmentAttempts.CountAsync());
            Assert.Equal(1, await db.UserModuleProgress.CountAsync());

            PracticeApp Practice(StudyDb context) => new(
                new PracticeService(new DraftRepository(context), TimeProvider.System),
                new UnitOfWork(context), new SaveDraftValidator(), new AnalyzeCodeValidator());

            var app = Practice(db);
            await Assert.ThrowsAsync<Rule>(() => app.GetDraftAsync(2, default));
            await Assert.ThrowsAsync<Rule>(() => app.SaveDraftAsync(2, new(null, "blocked"), default));
            await Assert.ThrowsAsync<Rule>(() => app.SaveDraftAsync(1, new("no editor", null), default));
            await app.SaveDraftAsync(0, new("class C {}", "SRP"), default);
            await app.SaveDraftAsync(0, new(null, "OCP"), default);
            await using var fresh = new StudyDb(options);
            var saved = await Practice(fresh).GetDraftAsync(0, default);
            Assert.Equal("class C {}", saved.Code);
            Assert.Equal("OCP", saved.Interview);
            Assert.Single(await fresh.InterviewAnswers.ToListAsync());

            var journeyApp = new JourneyApp(new UnitOfWork(fresh),
                new JourneyService(new JourneyRepository(fresh), new CourseRepository(fresh), TimeProvider.System),
                new SubmitLessonValidator(), new RedeemRewardValidator());
            var current = await journeyApp.GetAsync(default);
            await Assert.ThrowsAsync<Rule>(() => journeyApp.RedeemAsync(new(current.Version, 1), default));
            Assert.Empty(await fresh.RewardRedemptions.ToListAsync());
            Assert.Equal(100, await fresh.XpTransactions.SumAsync(x => x.Delta));
        }
        finally { await db.Database.EnsureDeletedAsync(); }
    }
}
