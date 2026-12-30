using DevQuest.API;
using DevQuest.Repository.Context;
using DevQuest.Repository.Seeds;
using Microsoft.EntityFrameworkCore;

var app = ApiHost.Build(WebApplication.CreateBuilder(args));

await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<StudyDb>();
    await db.Database.MigrateAsync();
    await DatabaseSeed.Initialize(db);
}

await app.RunAsync();
