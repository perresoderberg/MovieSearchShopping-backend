namespace MB.Domain.Common;

public static class DomainErrors
{
    public static Error NullValue(string name) =>
        new(ErrorCodes.NullValue, $"{name} cannot be null.");

    public static Error EmptyValue(string name) =>
        new(ErrorCodes.EmptyValue, $"{name} cannot be empty.");

    public static Error InvalidValue(string name) =>
        new(ErrorCodes.InvalidValue, $"{name} is invalid.");

    public static Error OutOfRange(string name) =>
        new(ErrorCodes.OutOfRange, $"{name} is out of range.");

    public static Error NotFound(string name) =>
        new(ErrorCodes.NotFound, $"{name} was not found.");

    public static Error ExternalServiceFailure(string name, string? message = null) =>
        new(ErrorCodes.ExternalServiceFailure, $"{name} external call failed. {message}".Trim());

    public static Error DeserializationFailure(string name) =>
        new(ErrorCodes.DeserializationFailure, $"{name} could not be deserialized.");
}
