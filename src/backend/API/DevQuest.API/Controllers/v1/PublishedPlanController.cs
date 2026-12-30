using DevQuest.API.Extensions;
using DevQuest.Application.Interface;
using DevQuest.Entities;
using Microsoft.AspNetCore.Mvc;

namespace DevQuest.API.Controllers.v1;

[ApiController]
[Route("api/v1/published-plans")]
public sealed class PublishedPlanController(IPublishedPlanApp app) : ControllerBase
{
    [HttpGet]
    public Task<PublishedPlan[]> List(CancellationToken ct) => app.ListAsync(ct);

    [HttpPost("{draftId:guid}/{version:int}")]
    public async Task<ActionResult<PublishedPlan>> Publish(Guid draftId, int version, CancellationToken ct) =>
        this.Respond(await app.PublishAsync(draftId, version, ct));

    [HttpPut("{id:int}/active")]
    public async Task<IActionResult> Activate(int id, CancellationToken ct) =>
        this.Respond(await app.ActivateAsync(id, ct));
}
