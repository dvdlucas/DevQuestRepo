using DevQuest.Repository.Context;
using DevQuest.Repository.Interface;
using DevQuest.Entities;
using Microsoft.EntityFrameworkCore;

namespace DevQuest.Repository.Repository;

public sealed class DraftRepository(StudyDb db) : IDraftRepository
{
    public async Task<DraftState> LoadAsync(int moduleId, bool forUpdate, CancellationToken ct)
    {
        var user = forUpdate
            ? await db.Users.FromSqlRaw("SELECT * FROM dbo.Users WITH (UPDLOCK,HOLDLOCK)").SingleAsync(ct)
            : await db.Users.AsNoTracking().SingleAsync(ct);

        var moduleIds = await (from module in db.Modules
                               join day in db.StudyDays on module.DayId equals day.Id
                               where day.PlanId == user.ActivePlanId
                               orderby day.Id, module.Id
                               select module.Id).ToListAsync(ct);
        var position = moduleIds.IndexOf(moduleId);
        var available = position >= 0 && position <= user.Passed;
        var exercise = await db.CodeExercises.SingleOrDefaultAsync(x => x.ModuleId == moduleId, ct);
        var interview = await db.InterviewAnswers.SingleOrDefaultAsync(
            x => x.UserId == user.Id && x.ModuleId == moduleId, ct);
        var code = exercise == null ? null : await db.CodeSubmissions.SingleOrDefaultAsync(
            x => x.UserId == user.Id && x.ExerciseId == exercise.Id, ct);

        return new DraftState(user, available, exercise, code, interview);
    }

    public void AddCode(CodeSubmission code) => db.CodeSubmissions.Add(code);
    public void AddInterview(InterviewAnswer answer) => db.InterviewAnswers.Add(answer);
}
