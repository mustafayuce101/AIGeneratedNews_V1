namespace NewsPlatform.Application.Common;

public class Result<T>
{
    public bool IsSuccess { get; private set; }
    public T? Value { get; private set; }
    public string? Error { get; private set; }
    public IEnumerable<string> ValidationErrors { get; private set; } = Enumerable.Empty<string>();

    public static Result<T> Success(T value) => new() { IsSuccess = true, Value = value };
    public static Result<T> Failure(string error) => new() { IsSuccess = false, Error = error };
    public static Result<T> ValidationFailure(IEnumerable<string> errors) =>
        new() { IsSuccess = false, ValidationErrors = errors, Error = "Validation failed" };
}

public class Result
{
    public bool IsSuccess { get; private set; }
    public string? Error { get; private set; }
    public IEnumerable<string> ValidationErrors { get; private set; } = Enumerable.Empty<string>();

    public static Result Success() => new() { IsSuccess = true };
    public static Result Failure(string error) => new() { IsSuccess = false, Error = error };
    public static Result ValidationFailure(IEnumerable<string> errors) =>
        new() { IsSuccess = false, ValidationErrors = errors, Error = "Validation failed" };
}
