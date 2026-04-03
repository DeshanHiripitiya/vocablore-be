namespace Vocablore.Shared.Common;

/// <summary>
/// Discriminated union result type. Avoids throwing exceptions for domain-level failures.
/// </summary>
public class Result<T>
{
    public T? Value { get; }
    public string? Error { get; }
    public bool IsSuccess => Error is null;
    public bool IsFailure => !IsSuccess;

    private Result(T value) { Value = value; }
    private Result(string error) { Error = error; }

    public static Result<T> Success(T value) => new(value);
    public static Result<T> Failure(string error) => new(error);
}

public class Result
{
    public string? Error { get; }
    public bool IsSuccess => Error is null;
    public bool IsFailure => !IsSuccess;

    private Result() { }
    private Result(string error) { Error = error; }

    public static Result Success() => new();
    public static Result Failure(string error) => new(error);
}
