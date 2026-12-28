using DevQuest.API.Model.Request;
using FluentValidation;
namespace DevQuest.Services.Validator.Journey;
public sealed class RedeemRewardValidator : AbstractValidator<RedeemRewardRequest>
{
    public RedeemRewardValidator()
    {
        RuleFor(x => x.Version).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Id).GreaterThanOrEqualTo(0);

    }
}
