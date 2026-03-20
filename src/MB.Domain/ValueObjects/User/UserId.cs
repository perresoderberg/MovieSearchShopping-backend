using MB.Domain.Common;

namespace MB.Domain.ValueObjects.User;

public readonly record struct UserId
{
    public Guid Value { get; }

    private UserId(Guid value)
    {
        Value = value;
    }

    public static UserId Create() => new(Guid.NewGuid());

    public static Result<UserId> Create(Guid value)
    {
        if (value == Guid.Empty)
            return Result<UserId>.Fail(DomainErrors.InvalidValue(nameof(UserId)));
        return Result<UserId>.Ok(new UserId(value));
    }
}
