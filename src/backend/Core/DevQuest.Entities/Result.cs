namespace DevQuest.Entities;

public enum Failure
{
    InvalidInput,
    StaleVersion,
    InsufficientBalance,
    RewardNotFound,
    RestUnavailable,
    ModuleLocked,
    InvalidChoice,
    EditorUnavailable,
    DraftNotFound,
    PlanIncomplete,
    PracticeBusy
}

public class Result
{
    private protected Result(Failure? error) => Error = error;

    public Failure? Error { get; }
    public bool IsSuccess => Error is null;

    public static Result Success() => new(null);
    public static Result Fail(Failure error) => new(error);
}

public sealed class Result<T> : Result where T : notnull
{
    private readonly T? value;

    private Result(T? value, Failure? error) : base(error) => this.value = value;

    public T Value => IsSuccess ? value! : throw new InvalidOperationException("O resultado não contém um valor.");

    public static Result<T> Success(T value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return new(value, null);
    }

    public new static Result<T> Fail(Failure error) => new(default, error);

    public Result<U> Map<U>(Func<T, U> map) where U : notnull =>
        Error is Failure failure ? Result<U>.Fail(failure) : Result<U>.Success(map(Value));
}
