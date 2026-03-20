namespace MB.Domain.Common;

public readonly record struct Error(string Code, string Message)
{
    public static readonly Error None = new(string.Empty, string.Empty);
}

public static class ErrorCodes
{
    public const string NullValue = nameof(NullValue);
    public const string EmptyValue = nameof(EmptyValue);
    public const string InvalidValue = nameof(InvalidValue);
    public const string OutOfRange = nameof(OutOfRange);
    public const string NotFound = nameof(NotFound);
    public const string Unauthorized = nameof(Unauthorized);
    public const string ExternalServiceFailure = nameof(ExternalServiceFailure);
    public const string DeserializationFailure = nameof(DeserializationFailure);
    public const string ConcurrencyConflict = nameof(ConcurrencyConflict);
    public const string PreconditionRequired = nameof(PreconditionRequired);
}
