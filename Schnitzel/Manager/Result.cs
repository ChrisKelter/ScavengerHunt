namespace Schnitzel.Manager;

public record Result(bool IsSuccess, string Reason);

public record Result<T>(T Value, bool IsSuccess, string Reason) : Result(IsSuccess, Reason);

public record SuccessResult() : Result(true, null!);
public record SuccessResult<T>(T Value) : Result<T>(Value, true, null!);
public record ErrorResult(string Reason) : Result(false, Reason);
public record ErrorResult<T>(string Reason) : Result<T>(default!, false, Reason);

public static class ResultExtensions
{
    public static SuccessResult<T> Success<T>(T value) => new(value);
    public static SuccessResult Success() => new();
}