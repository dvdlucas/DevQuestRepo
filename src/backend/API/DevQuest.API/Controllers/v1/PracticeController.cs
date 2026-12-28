using DevQuest.API.Model.Request;
using DevQuest.API.Model.Response;
using DevQuest.Application.Interface;
using Microsoft.AspNetCore.Mvc;
namespace DevQuest.API.Controllers.v1;

[ApiController]
[Route("api/v1/practice")]
public sealed class PracticeController(IPracticeApp app) : ControllerBase
{
    [HttpPost("solid/{mode}"), HttpPost("/api/practice/solid/{mode}")]
    [RequestSizeLimit(128000)]
    public async Task<ActionResult<Review>> Evaluate(string mode, [FromBody] AnalyzeCodeRequest request, CancellationToken ct)
    {
        if (mode is not ("review" or "compile")) return NotFound();
        return await app.EvaluateAsync(mode, request, ct);
    }

    [HttpGet("drafts/{id:int}")]
    public Task<DraftResponse> GetDraft(int id, CancellationToken ct) => app.GetDraftAsync(id, ct);

    [HttpPut("drafts/{id:int}")]
    public async Task<IActionResult> SaveDraft(int id, [FromBody] SaveDraftRequest request, CancellationToken ct)
    {
        await app.SaveDraftAsync(id, request, ct);
        return NoContent();
    }
}
