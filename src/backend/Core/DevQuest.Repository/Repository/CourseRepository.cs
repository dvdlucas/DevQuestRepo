using DevQuest.Entities;
using DevQuest.Repository.Context;
using DevQuest.Repository.Interface;
using Microsoft.EntityFrameworkCore;
namespace DevQuest.Repository.Repository;

public sealed class CourseRepository(StudyDb db) : ICourseRepository
{
    public async Task<Topic[]> GetTopicsAsync(CancellationToken ct)
    {
        var days = await db.StudyDays.AsNoTracking().OrderBy(x => x.Id).ToListAsync(ct);
        var modules = await db.Modules.AsNoTracking().OrderBy(x => x.Id).ToListAsync(ct);
        var resources = await db.LearningResources.AsNoTracking().ToDictionaryAsync(x => x.ModuleId, ct);
        var questions = await db.Questions.AsNoTracking().ToDictionaryAsync(x => x.ModuleId, ct);
        var choices = (await db.QuestionOptions.AsNoTracking().OrderBy(x => x.Id).ToListAsync(ct)).ToLookup(x => x.QuestionId);
        Lesson Map(StudyModule m)
        {
            var q = questions[m.Id];
            var r = resources[m.Id];
            var options = choices[q.Id];
            return new Lesson(m.Title, m.Guide, m.Task, r.Video, r.Doc, q.Text,
                options.Where(o => !o.Written).OrderByDescending(o => o.Correct).Select(o => o.Text).ToArray(),
                q.Prompt, options.Where(o => o.Written && o.Correct).Select(o => o.Text).ToArray(), q.Hint);
        }
        return days.Select(d => new Topic(d.Name, d.Lab, modules.Where(m => m.DayId == d.Id).Select(Map).ToArray())).ToArray();
    }
}
