namespace DevQuest.Entities;

public sealed record PlanModule(string Name, string Guide, string Task, string Video, string Documentation,
    string Interview, string StarterCode);

public sealed record PlanDay(string Name, PlanModule[] Modules);
public sealed record PlanContent(string Name, PlanDay[] Days);
public sealed record PlanDraft(Guid Id, int Version, bool Archived, PlanContent Content);
