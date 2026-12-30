using DevQuest.Entities;
using DevQuest.Repository.Context;
using DevQuest.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace DevQuest.Repository.Repository;

public sealed class PublishedPlanRepository(StudyDb db) : IPublishedPlanRepository
{
    public Task<User> LockUserAsync(CancellationToken ct) =>
        db.Users.FromSqlRaw("SELECT * FROM dbo.Users WITH (UPDLOCK,HOLDLOCK)").SingleAsync(ct);

    public Task<PublishedPlan[]> ListAsync(CancellationToken ct) =>
        (from user in db.Users
         from plan in db.StudyPlans
         orderby plan.Id
         select new PublishedPlan(plan.Id, plan.Name, plan.DraftVersion, user.ActivePlanId == plan.Id))
            .ToArrayAsync(ct);

    public Task<StudyPlan?> FindAsync(int id, CancellationToken ct) =>
        db.StudyPlans.SingleOrDefaultAsync(p => p.Id == id, ct);

    public Task<int?> FindVersionAsync(Guid draftId, int version, CancellationToken ct) =>
        db.StudyPlans.Where(p => p.SourceDraftId == draftId && p.DraftVersion == version)
            .Select(p => (int?)p.Id).SingleOrDefaultAsync(ct);

    public Task<int> CountPassedAsync(int userId, int planId, CancellationToken ct) =>
        (from progress in db.UserModuleProgress
         join module in db.Modules on progress.ModuleId equals module.Id
         join day in db.StudyDays on module.DayId equals day.Id
         where progress.UserId == userId && day.PlanId == planId
         select progress.Id).CountAsync(ct);

    public async Task<int> AddAsync(Guid draftId, int version, PlanContent content, CancellationToken ct)
    {
        // O serviço mantém o bloqueio do usuário até o commit. As chaves da carga inicial são preservadas.
        var planId = await NextAsync(db.StudyPlans.Select(x => x.Id), ct);
        var dayId = await NextAsync(db.StudyDays.Select(x => x.Id), ct);
        var moduleId = await NextAsync(db.Modules.Select(x => x.Id), ct);
        var optionId = await NextAsync(db.QuestionOptions.Select(x => x.Id), ct);
        db.StudyPlans.Add(new StudyPlan { Id = planId, Name = content.Name, SourceDraftId = draftId, DraftVersion = version });

        foreach (var day in content.Days)
        {
            db.StudyDays.Add(new StudyDay { Id = dayId, PlanId = planId, Name = day.Name.Trim() });
            foreach (var module in day.Modules)
            {
                var quiz = module.Quiz!;
                db.Modules.Add(new StudyModule
                {
                    Id = moduleId, DayId = dayId, Title = module.Name.Trim(), Guide = module.Guide,
                    Task = module.Task, Interview = module.Interview
                });
                db.LearningResources.Add(new LearningResource
                {
                    Id = moduleId, ModuleId = moduleId, Video = module.Video, Doc = module.Documentation
                });
                db.Questions.Add(new Question
                {
                    Id = moduleId, ModuleId = moduleId, Text = quiz.Question,
                    Prompt = quiz.Prompt, Hint = quiz.Hint
                });
                db.QuestionOptions.AddRange(
                    new QuestionOption { Id = optionId++, QuestionId = moduleId, Text = quiz.Correct.Trim(), Correct = true },
                    new QuestionOption { Id = optionId++, QuestionId = moduleId, Text = quiz.Incorrect.Trim() },
                    new QuestionOption { Id = optionId++, QuestionId = moduleId, Text = quiz.Answer.Trim(), Correct = true, Written = true });
                if (!string.IsNullOrWhiteSpace(module.StarterCode))
                    db.CodeExercises.Add(new CodeExercise { Id = moduleId, ModuleId = moduleId, Starter = module.StarterCode });
                moduleId++;
            }
            dayId++;
        }

        return planId;
    }

    private static async Task<int> NextAsync(IQueryable<int> keys, CancellationToken ct) =>
        (await keys.Select(id => (int?)id).MaxAsync(ct) ?? 0) + 1;
}
