using DevQuest.Services.Validator;
using DevQuest.Entities;
using DevQuest.API.Model.Request;
using DevQuest.Application;
using DevQuest.Application.Interface;
using DevQuest.Repository.Context;
using DevQuest.Repository.Interface;
using DevQuest.Repository.Repository;
using DevQuest.Service.Interfaces;
using DevQuest.Services;
using DevQuest.Services.Validator.Journey;
using DevQuest.Services.Validator.Practice;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
namespace DevQuest.API.Extensions;
public static class DependencyInjection
{
    public static void AddDevQuest(this IServiceCollection services, IConfiguration configuration)
    {
        var connection = configuration.ResolveDatabase();
        var xp = configuration.GetSection("Xp");
        services.AddSingleton(new XpPolicy(
            xp.GetValue("Module", XpPolicy.Default.Module),
            xp.GetValue("Review", XpPolicy.Default.Review),
            xp.GetValue("DailyPenalty", XpPolicy.Default.DailyPenalty)));
        services.AddDbContext<StudyDb>(options => options.UseSqlServer(connection));
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<IPublishedPlanRepository, PublishedPlanRepository>();
        services.AddScoped<IPublishedPlanService, PublishedPlanService>();
        services.AddScoped<IPublishedPlanApp, PublishedPlanApp>();
        services.AddScoped<IPlanDraftRepository, PlanDraftRepository>();
        services.AddScoped<IPlanDraftService, PlanDraftService>();
        services.AddScoped<IPlanDraftApp, PlanDraftApp>();
        services.AddScoped<IValidator<PlanContent>, PlanContentValidator>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IJourneyRepository, JourneyRepository>();
        services.AddScoped<ICourseRepository, CourseRepository>();
        services.AddScoped<IDraftRepository, DraftRepository>();
        services.AddScoped<IJourneyService, JourneyService>();
        services.AddScoped<IPracticeService, PracticeService>();
        services.AddScoped<IJourneyApp, JourneyApp>();
        services.AddScoped<IPracticeApp, PracticeApp>();
        services.AddScoped<IValidator<SubmitLessonRequest>, SubmitLessonValidator>();
        services.AddScoped<IValidator<RedeemRewardRequest>, RedeemRewardValidator>();
        services.AddScoped<IValidator<AnalyzeCodeRequest>, AnalyzeCodeValidator>();
        services.AddScoped<IValidator<SaveDraftRequest>, SaveDraftValidator>();
    }
}
