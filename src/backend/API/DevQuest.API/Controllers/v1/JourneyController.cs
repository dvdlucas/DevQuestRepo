using DevQuest.API.Model.Request;
using DevQuest.API.Model.Response;
using DevQuest.Application.Interface;
using DevQuest.Entities;
using Microsoft.AspNetCore.Mvc;
namespace DevQuest.API.Controllers.v1;

[ApiController]
[Route("api/v1/journey")]
public sealed class JourneyController(IJourneyApp app) : ControllerBase
{
    [HttpGet, HttpGet("/api")]
    public Task<JourneyResponse> Get(CancellationToken ct) => app.GetAsync(ct);

    [HttpGet("history"), HttpGet("/api/history")]
    public Task<IReadOnlyList<Entry>> History(CancellationToken ct) => app.HistoryAsync(ct);

    [HttpPost("submit"), HttpPost("/api/submit")]
    public Task<JourneyResponse> Submit([FromBody] SubmitLessonRequest request, CancellationToken ct) => app.SubmitAsync(request, ct);

    [HttpPost("redeem"), HttpPost("/api/buy")]
    public Task<JourneyResponse> Redeem([FromBody] RedeemRewardRequest request, CancellationToken ct) => app.RedeemAsync(request, ct);
}
