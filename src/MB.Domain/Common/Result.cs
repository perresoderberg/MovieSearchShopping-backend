namespace MB.Domain.Common;

public readonly record struct Result<T>(bool IsSuccess, T? Value, Error Error)
{
    public bool IsFailure => !IsSuccess;

    public static Result<T> Ok(T value) => new(true, value, Error.None);
    public static Result<T> Fail(Error error) => new(false, default, error);
    public static Result<T> Fail(string code, string message) => new(false, default, new Error(code, message));
}

public readonly record struct Result(bool IsSuccess, Error Error)
{
    public bool IsFailure => !IsSuccess;

    public static Result Ok() => new(true, Error.None);
    public static Result Fail(Error error) => new(false, error);
    public static Result Fail(string code, string message) => new(false, new Error(code, message));
}
