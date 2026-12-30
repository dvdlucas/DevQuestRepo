using DevQuest.Entities;
using DevQuest.Repository.Context;
using DevQuest.Repository.Interface;
using Microsoft.EntityFrameworkCore;
namespace DevQuest.Repository.Repository;

public sealed class CourseRepository(StudyDb db) : ICourseRepository
{
    public async Task<Topic[]> GetTopicsAsync(CancellationToken ct)
    {
        var activePlan = await db.Users.Select(user => user.ActivePlanId).SingleAsync(ct);
        var days = await db.StudyDays.AsNoTracking().Where(day => day.PlanId == activePlan).OrderBy(x => x.Id).ToListAsync(ct);
        var dayIds = days.Select(day => day.Id).ToArray();
        var modules = await db.Modules.AsNoTracking().Where(module => dayIds.Contains(module.DayId)).OrderBy(x => x.Id).ToListAsync(ct);
        var moduleIds = modules.Select(module => module.Id).ToArray();
        var editors = (await db.CodeExercises.Where(e => moduleIds.Contains(e.ModuleId)).Select(e => e.ModuleId)
            .ToListAsync(ct)).ToHashSet();
        var resources = await db.LearningResources.AsNoTracking().Where(x => moduleIds.Contains(x.ModuleId)).ToDictionaryAsync(x => x.ModuleId, ct);
        var questions = await db.Questions.AsNoTracking().Where(x => moduleIds.Contains(x.ModuleId)).ToDictionaryAsync(x => x.ModuleId, ct);
        var choices = (await db.QuestionOptions.AsNoTracking().Where(x => moduleIds.Contains(x.QuestionId)).OrderBy(x => x.Id).ToListAsync(ct)).ToLookup(x => x.QuestionId);
        Lesson Map(StudyModule m)
        {
            var q = questions[m.Id];
            var r = resources[m.Id];
            var options = choices[q.Id];
            return new Lesson(m.Title, m.Guide, m.Task, r.Video, r.Doc, q.Text,
                options.Where(o => !o.Written).OrderByDescending(o => o.Correct).Select(o => o.Text).ToArray(),
                q.Prompt, options.Where(o => o.Written && o.Correct).Select(o => o.Text).ToArray(), q.Hint, m.Id, editors.Contains(m.Id), m.Interview);
        }
        return days.Select(d => new Topic(d.Name, d.Lab, modules.Where(m => m.DayId == d.Id).Select(Map).ToArray())).ToArray();
    }
}
