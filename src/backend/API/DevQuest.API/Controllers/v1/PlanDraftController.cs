using DevQuest.API.Extensions;
using DevQuest.API.Model.Request;
using DevQuest.Application.Interface;
using DevQuest.Entities;
using Microsoft.AspNetCore.Mvc;

namespace DevQuest.API.Controllers.v1;

[ApiController]
[Route("api/v1/plan-drafts")]
public sealed class PlanDraftController(IPlanDraftApp app) : ControllerBase
{
    [HttpGet]
    public Task<PlanDraft[]> List(CancellationToken ct) => app.ListAsync(ct);

    [HttpPost]
    public async Task<ActionResult<PlanDraft>> Create(PlanContent content, CancellationToken ct) =>
        this.Respond(await app.CreateAsync(content, ct));

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<PlanDraft>> Update(Guid id, UpdatePlanDraftRequest request, CancellationToken ct) =>
        this.Respond(await app.UpdateAsync(id, request.Version, request.Archived, request.Content, ct));
}
