using DevQuest.Entities;
using DevQuest.Repository.Context;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace DevQuest.Repository.Seeds;

public static class DatabaseSeed
{
    public static async Task Initialize(StudyDb db)
    {
        await using var tx = await db.Database.BeginTransactionAsync();
        var json = await db.Database.SqlQueryRaw<string>(
            "SELECT StateJson AS [Value] FROM dbo.Journey WITH (UPDLOCK,HOLDLOCK) WHERE Id=1").SingleAsync();
        if (!await db.Users.AnyAsync())
        {
            var topics = JsonSerializer.Deserialize<Topic[]>(Read("curso.json"))!;
            var legacy = JsonSerializer.Deserialize<LegacyState>(json)!;
            var shop = new Reward[] { new("Dia de folga", 300), new("Pedir um lanche", 400), new("Jantar no restaurante", 900), new("Tênis novo", 3000), new("Xbox", 12000) };
            SeedCatalog(db, topics, shop);
            var user = new User { Id = 1, Passed = legacy.Passed, Version = legacy.Version };
            db.Users.Add(user);
            await db.SaveChangesAsync();
            await ImportHistory(db, user.Id, legacy, topics.Sum(t => t.Lessons.Length), shop);
            await db.SaveChangesAsync();
        }
        await tx.CommitAsync();
        db.ChangeTracker.Clear();
    }

    private static string Read(string file)
    {
        using var stream = typeof(DatabaseSeed).Assembly.GetManifestResourceStream("DevQuest.Repository.Seeds." + file)
            ?? throw new InvalidDataException(file);
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    private static void SeedCatalog(StudyDb db, Topic[] topics, Reward[] shop)
    {
        db.StudyPlans.Add(new StudyPlan { Id = 1, Name = "Entrevistas .NET" });
        int module = 0, option = 0;
        for (int day = 0; day < topics.Length; day++)
        {
            var topic = topics[day];
            db.StudyDays.Add(new StudyDay { Id = day, PlanId = 1, Name = topic.Name, Lab = topic.Lab });
            foreach (var lesson in topic.Lessons)
            {
                db.Modules.Add(new StudyModule { Id = module, DayId = day, Title = lesson.Title, Guide = lesson.Guide, Task = lesson.Task });
                db.LearningResources.Add(new LearningResource { Id = module, ModuleId = module, Video = lesson.Video, Doc = lesson.Doc });
                db.Questions.Add(new Question { Id = module, ModuleId = module, Text = lesson.Question, Prompt = lesson.Prompt, Hint = lesson.Hint });
                foreach (var choice in lesson.Options)
                    db.QuestionOptions.Add(new QuestionOption { Id = option++, QuestionId = module, Text = choice, Correct = choice == lesson.Options[0] });
                foreach (var answer in lesson.Answers)
                    db.QuestionOptions.Add(new QuestionOption { Id = option++, QuestionId = module, Text = answer, Correct = true, Written = true });
                module++;
            }
        }
        for (int i = 0; i < shop.Length; i++) db.Rewards.Add(new RewardItem { Id = i, Name = shop[i].Name, Price = shop[i].Price });
        db.CodeExercises.Add(new CodeExercise { Id = 0, ModuleId = 0, Starter = Read("Checkout.txt").TrimEnd() });
    }

    private static async Task ImportHistory(StudyDb db, int userId, LegacyState old, int count, Reward[] shop)
    {
        db.Streaks.Add(new Streak { UserId = userId, Days = old.Streak, Checked = old.Checked });
        int passed = 0;
        foreach (var entry in old.Entries)
        {
            var row = new XpTransaction { UserId = userId, Day = entry.Day, Label = entry.Label, Delta = entry.Delta };
            db.XpTransactions.Add(row);
            if (entry.Delta > 0)
            {
                db.UserModuleProgress.Add(new Progress { UserId = userId, Day = entry.Day, ModuleId = passed % count, Review = passed >= count });
                passed++;
            }
            else if (Array.FindIndex(shop, r => r.Name == entry.Label) is var index && index >= 0)
            {
                await db.SaveChangesAsync();
                db.RewardRedemptions.Add(new Redemption { UserId = userId, RewardId = index, TransactionId = row.Id });
            }
        }
        if (passed != old.Passed) throw new InvalidDataException("Histórico e aprovações divergentes. Importação cancelada.");
    }

    private sealed record LegacyState
    {
        public int Version { get; init; }
        public int Passed { get; init; }
        public int Streak { get; init; }
        public DateOnly? Checked { get; init; }
        public Entry[] Entries { get; init; } = [];
    }
}
