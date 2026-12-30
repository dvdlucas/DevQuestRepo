using DevQuest.API.Extensions;
using DevQuest.API.Middlewares;
using DevQuest.API.Model.Request;
using DevQuest.API.Model.Response;
using DevQuest.Application.Interface;
using DevQuest.Entities;
using Microsoft.AspNetCore.Mvc;
namespace DevQuest.API.Controllers.v1;

[ApiController]
[ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
[ProducesResponseType(typeof(ApiError), StatusCodes.Status409Conflict)]
[ProducesResponseType(typeof(ApiError), StatusCodes.Status500InternalServerError)]
[Route("api/v1/journey")]
public sealed class JourneyController(IJourneyApp app) : ControllerBase
{
    [HttpGet, HttpGet("/api")]
    [ProducesResponseType(typeof(JourneyResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<JourneyResponse>> Get(CancellationToken ct) =>
        this.Respond(await app.GetAsync(ct));

    [HttpGet("history"), HttpGet("/api/history")]
    [ProducesResponseType(typeof(IReadOnlyList<Entry>), StatusCodes.Status200OK)]
    public Task<IReadOnlyList<Entry>> History(CancellationToken ct) => app.HistoryAsync(ct);

    [HttpPost("submit"), HttpPost("/api/submit")]
    [ProducesResponseType(typeof(JourneyResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<JourneyResponse>> Submit([FromBody] SubmitLessonRequest request, CancellationToken ct) =>
        this.Respond(await app.SubmitAsync(request, ct));

    [HttpPost("redeem"), HttpPost("/api/buy")]
    [ProducesResponseType(typeof(JourneyResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<JourneyResponse>> Redeem([FromBody] RedeemRewardRequest request, CancellationToken ct) =>
        this.Respond(await app.RedeemAsync(request, ct));
}
