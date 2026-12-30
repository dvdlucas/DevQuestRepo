using DevQuest.API.Extensions;
using DevQuest.API.Middlewares;
using DevQuest.API.Model.Request;
using DevQuest.API.Model.Response;
using DevQuest.Application.Interface;
using Microsoft.AspNetCore.Mvc;
namespace DevQuest.API.Controllers.v1;

[ApiController]
[ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
[ProducesResponseType(typeof(ApiError), StatusCodes.Status409Conflict)]
[ProducesResponseType(typeof(ApiError), StatusCodes.Status500InternalServerError)]
[Route("api/v1/practice")]
public sealed class PracticeController(IPracticeApp app) : ControllerBase
{
    [HttpPost("solid/{mode}"), HttpPost("/api/practice/solid/{mode}")]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status408RequestTimeout)]
    [RequestSizeLimit(128000)]
    [ProducesResponseType(typeof(Review), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Review>> Evaluate(string mode, [FromBody] AnalyzeCodeRequest request, CancellationToken ct)
    {
        if (mode is not ("review" or "compile")) return NotFound();
        return this.Respond(await app.EvaluateAsync(mode, request, ct));
    }

    [HttpGet("drafts/{id:int}")]
    [ProducesResponseType(typeof(DraftResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<DraftResponse>> GetDraft(int id, CancellationToken ct) =>
        this.Respond(await app.GetDraftAsync(id, ct));

    [HttpPut("drafts/{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> SaveDraft(int id, [FromBody] SaveDraftRequest request, CancellationToken ct)
    {
        return this.Respond(await app.SaveDraftAsync(id, request, ct));
    }
}
