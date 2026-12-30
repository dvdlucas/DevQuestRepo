using DevQuest.Entities;
using Microsoft.EntityFrameworkCore;
namespace DevQuest.Repository.Context;
public sealed class StudyDb(DbContextOptions<StudyDb> options, TimeProvider? clock = null) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<StudyPlan> StudyPlans => Set<StudyPlan>();
    public DbSet<StudyDay> StudyDays => Set<StudyDay>();
    public DbSet<StudyModule> Modules => Set<StudyModule>();
    public DbSet<LearningResource> LearningResources => Set<LearningResource>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<QuestionOption> QuestionOptions => Set<QuestionOption>();
    public DbSet<RewardItem> Rewards => Set<RewardItem>();
    public DbSet<CodeExercise> CodeExercises => Set<CodeExercise>();
    public DbSet<Streak> Streaks => Set<Streak>();
    public DbSet<Progress> UserModuleProgress => Set<Progress>();
    public DbSet<XpTransaction> XpTransactions => Set<XpTransaction>();
    public DbSet<Redemption> RewardRedemptions => Set<Redemption>();
    public DbSet<Attempt> AssessmentAttempts => Set<Attempt>();
    public DbSet<CodeSubmission> CodeSubmissions => Set<CodeSubmission>();
    public DbSet<InterviewAnswer> InterviewAnswers => Set<InterviewAnswer>();
    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        StampChanges();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        StampChanges();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void StampChanges()
    {
        var now = (clock ?? TimeProvider.System).GetUtcNow();
        foreach (var entry in ChangeTracker.Entries<AuditedEntity>())
        {
            if (entry.State == EntityState.Added)
                entry.Property(x => x.CreatedAt).CurrentValue = now;
            else if (entry.State == EntityState.Modified)
                entry.Property(x => x.CreatedAt).IsModified = false;
            else
                continue;

            entry.Property(x => x.UpdatedAt).CurrentValue = now;
        }
    }

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<PlanDraftRecord>().ToTable("PlanDrafts");
        model.Entity<User>().Property(x => x.ActivePlanId).HasDefaultValue(1);
        model.Entity<StudyPlan>().HasIndex(x => new { x.SourceDraftId, x.DraftVersion }).IsUnique();
        model.Entity<User>().ToTable("Users");
        model.Entity<User>().Property(x => x.Id).ValueGeneratedNever();
        model.Entity<StudyPlan>().ToTable("StudyPlans");
        model.Entity<StudyPlan>().Property(x => x.Id).ValueGeneratedNever();
        model.Entity<StudyDay>().ToTable("StudyDays");
        model.Entity<StudyDay>().Property(x => x.Id).ValueGeneratedNever();
        model.Entity<StudyDay>().HasOne<StudyPlan>().WithMany().HasForeignKey(x => x.PlanId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<StudyModule>().ToTable("Modules");
        model.Entity<StudyModule>().Property(x => x.Id).ValueGeneratedNever();
        model.Entity<StudyModule>().HasOne<StudyDay>().WithMany().HasForeignKey(x => x.DayId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<LearningResource>().ToTable("LearningResources");
        model.Entity<LearningResource>().Property(x => x.Id).ValueGeneratedNever();
        model.Entity<LearningResource>().HasOne<StudyModule>().WithMany().HasForeignKey(x => x.ModuleId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<Question>().ToTable("Questions");
        model.Entity<Question>().Property(x => x.Id).ValueGeneratedNever();
        model.Entity<Question>().HasOne<StudyModule>().WithMany().HasForeignKey(x => x.ModuleId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<QuestionOption>().ToTable("QuestionOptions");
        model.Entity<QuestionOption>().Property(x => x.Id).ValueGeneratedNever();
        model.Entity<QuestionOption>().HasOne<Question>().WithMany().HasForeignKey(x => x.QuestionId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<RewardItem>().ToTable("Rewards");
        model.Entity<RewardItem>().Property(x => x.Id).ValueGeneratedNever();
        model.Entity<CodeExercise>().ToTable("CodeExercises");
        model.Entity<CodeExercise>().Property(x => x.Id).ValueGeneratedNever();
        model.Entity<CodeExercise>().HasOne<StudyModule>().WithMany().HasForeignKey(x => x.ModuleId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<Streak>().ToTable("Streaks");
        model.Entity<Streak>().HasOne<User>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<Progress>().ToTable("UserModuleProgress");
        model.Entity<Progress>().HasOne<User>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<Progress>().HasOne<StudyModule>().WithMany().HasForeignKey(x => x.ModuleId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<XpTransaction>().ToTable("XpTransactions");
        model.Entity<XpTransaction>().HasOne<User>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<Redemption>().ToTable("RewardRedemptions");
        model.Entity<Redemption>().HasOne<User>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<Redemption>().HasOne<RewardItem>().WithMany().HasForeignKey(x => x.RewardId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<Redemption>().HasOne<XpTransaction>().WithMany().HasForeignKey(x => x.TransactionId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<Attempt>().ToTable("AssessmentAttempts");
        model.Entity<Attempt>().HasOne<User>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<Attempt>().HasOne<StudyModule>().WithMany().HasForeignKey(x => x.ModuleId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<CodeSubmission>().ToTable("CodeSubmissions");
        model.Entity<CodeSubmission>().HasOne<User>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<CodeSubmission>().HasOne<CodeExercise>().WithMany().HasForeignKey(x => x.ExerciseId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<InterviewAnswer>().ToTable("InterviewAnswers");
        model.Entity<InterviewAnswer>().HasOne<User>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<InterviewAnswer>().HasOne<StudyModule>().WithMany().HasForeignKey(x => x.ModuleId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<Streak>().HasIndex(x => x.UserId).IsUnique();
        model.Entity<InterviewAnswer>().HasIndex(x => new { x.UserId, x.ModuleId }).IsUnique();
        model.Entity<CodeSubmission>().HasIndex(x => new { x.UserId, x.ExerciseId }).IsUnique();
        model.Entity<Redemption>().HasIndex(x => x.TransactionId).IsUnique();
        model.Entity<LearningResource>().HasIndex(x => x.ModuleId).IsUnique();
        model.Entity<Question>().HasIndex(x => x.ModuleId).IsUnique();
        model.Entity<User>().Property(x => x.Version).IsConcurrencyToken();
        model.Entity<XpTransaction>().HasIndex(x => new { x.UserId, x.Day });
    }
}
