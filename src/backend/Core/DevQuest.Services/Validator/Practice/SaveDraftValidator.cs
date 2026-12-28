using DevQuest.API.Model.Request;
using FluentValidation;
namespace DevQuest.Services.Validator.Practice;
public sealed class SaveDraftValidator : AbstractValidator<SaveDraftRequest>
{
    public SaveDraftValidator()
    {
        RuleFor(x => x.Code).MaximumLength(16000);
        RuleFor(x => x.Interview).MaximumLength(20000);
        RuleFor(x => x).Must(x => x.Code != null || x.Interview != null).WithMessage("Informe o código ou a entrevista.");
    }
}
