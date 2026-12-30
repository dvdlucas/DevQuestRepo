using DevQuest.Entities;

namespace DevQuest.Repository.Interface;

public interface IUnitOfWork
{
    Task<T> ExecuteAsync<T>(Func<Task<T>> work, CancellationToken ct) where T : Result;
}
