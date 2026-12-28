using DevQuest.API.Extensions;
using DevQuest.API.Middlewares;
using DevQuest.Repository.Context;
using DevQuest.Repository.Seeds;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddDevQuest(builder.Configuration);
builder.Services.AddExceptionHandler<ApiErrors>();
builder.Services.AddProblemDetails();

var app = builder.Build();
await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<StudyDb>();
    await db.Database.MigrateAsync();
    await DatabaseSeed.Initialize(db);
}
app.UseExceptionHandler();
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();
app.MapFallbackToFile("index.html");
app.Run();
