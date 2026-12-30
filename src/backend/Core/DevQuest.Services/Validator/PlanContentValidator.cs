using DevQuest.Entities;
using FluentValidation;

namespace DevQuest.Services.Validator;

public sealed class PlanContentValidator : AbstractValidator<PlanContent>
{
    public PlanContentValidator()
    {
        RuleFor(plan => plan.Name).NotEmpty().MaximumLength(120);
        RuleFor(plan => plan.Days).NotNull().Must(days => days is { Length: <= 30 });
        RuleForEach(plan => plan.Days).NotNull().ChildRules(day =>
        {
            day.RuleFor(d => d.Name).NotNull().MaximumLength(120);
            day.RuleFor(d => d.Modules).NotNull().Must(modules => modules is { Length: <= 12 });
            day.RuleForEach(d => d.Modules).NotNull().ChildRules(module =>
            {
                module.RuleFor(m => m.Name).NotNull().MaximumLength(120);
                module.RuleFor(m => m.Guide).NotNull().MaximumLength(4000);
                module.RuleFor(m => m.Task).NotNull().MaximumLength(4000);
                module.RuleFor(m => m.Interview).NotNull().MaximumLength(4000);
                module.RuleFor(m => m.StarterCode).NotNull().MaximumLength(8000);
                module.RuleFor(m => m.Quiz!).ChildRules(quiz =>
                {
                    quiz.RuleFor(q => q.Question).NotNull().MaximumLength(4000);
                    quiz.RuleFor(q => q.Correct).NotNull().MaximumLength(4000);
                    quiz.RuleFor(q => q.Incorrect).NotNull().MaximumLength(4000);
                    quiz.RuleFor(q => q.Prompt).NotNull().MaximumLength(4000);
                    quiz.RuleFor(q => q.Answer).NotNull().MaximumLength(4000);
                    quiz.RuleFor(q => q.Hint).NotNull().MaximumLength(4000);
                });
                module.RuleFor(m => m.Video).NotNull().MaximumLength(2048).Must(IsOptionalLink);
                module.RuleFor(m => m.Documentation).NotNull().MaximumLength(2048).Must(IsOptionalLink);
            });
        });
    }

    private static bool IsOptionalLink(string value) => value == "" ||
        (Uri.TryCreate(value, UriKind.Absolute, out var uri) && uri.Scheme is "http" or "https" && uri.Host.Length > 0);
}
