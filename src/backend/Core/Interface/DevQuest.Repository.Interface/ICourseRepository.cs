using DevQuest.Entities;
namespace DevQuest.Repository.Interface;
public interface ICourseRepository
{
    Task<Topic[]> GetTopicsAsync(CancellationToken ct);
}
