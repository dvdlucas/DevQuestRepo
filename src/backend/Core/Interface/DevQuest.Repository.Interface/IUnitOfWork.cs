namespace DevQuest.Repository.Interface;

public interface IUnitOfWork
{
    Task ExecuteAsync(Func<Task> work, CancellationToken ct);
    Task<T> ExecuteAsync<T>(Func<Task<T>> work, CancellationToken ct);
}
