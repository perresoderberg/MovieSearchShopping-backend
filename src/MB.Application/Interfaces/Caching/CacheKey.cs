using MB.Domain.Common;
using MB.Extensions;

namespace MB.Application.Interfaces.Caching;

public readonly record struct CacheKey(string Value)
{
    public static Result<CacheKey> Create(string? value)
    {
        if (value.MissingValue())
        {
            return Result<CacheKey>.Fail(DomainErrors.EmptyValue(nameof(CacheKey)));
        }

        return Result<CacheKey>.Ok(new CacheKey(value!.Trim()));
    }
}
