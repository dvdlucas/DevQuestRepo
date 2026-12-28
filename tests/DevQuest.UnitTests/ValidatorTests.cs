using DevQuest.Services.Validator.Journey;
using DevQuest.Services.Validator.Practice;
using Xunit;

namespace DevQuest.UnitTests;
public class ValidatorTests
{
    [Fact]
    public void BlankAnswerIsRejected() => Assert.False(new SubmitLessonValidator().Validate(new DevQuest.API.Model.Request.SubmitLessonRequest(0, 0, "A", " ")).IsValid);
    [Fact]
    public void InvalidRewardIsRejected() => Assert.False(new RedeemRewardValidator().Validate(new DevQuest.API.Model.Request.RedeemRewardRequest(1, -1)).IsValid);
    [Fact]
    public void LongCodeIsRejected() => Assert.False(new AnalyzeCodeValidator().Validate(new DevQuest.API.Model.Request.AnalyzeCodeRequest(new string('a', 16001))).IsValid);
    [Fact]
    public void MissingDraftIsRejected() => Assert.False(new SaveDraftValidator().Validate(new DevQuest.API.Model.Request.SaveDraftRequest(null, null)).IsValid);
}
