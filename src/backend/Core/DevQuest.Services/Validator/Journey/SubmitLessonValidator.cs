using DevQuest.API.Model.Request;
using FluentValidation;
namespace DevQuest.Services.Validator.Journey;
public sealed class SubmitLessonValidator : AbstractValidator<SubmitLessonRequest>
{
    public SubmitLessonValidator()
    {
        RuleFor(x => x.Version).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Id).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Choice).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Answer).NotEmpty().MaximumLength(300);

    }
}
