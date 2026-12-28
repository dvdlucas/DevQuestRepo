using DevQuest.API.Model.Request;
using FluentValidation;
namespace DevQuest.Services.Validator.Practice;
public sealed class AnalyzeCodeValidator : AbstractValidator<AnalyzeCodeRequest>
{
    public AnalyzeCodeValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(16000);

    }
}
