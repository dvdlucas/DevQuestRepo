using DevQuest.Entities;

namespace DevQuest.API.Model.Request;

public sealed record UpdatePlanDraftRequest(int Version, PlanContent Content, bool Archived);
