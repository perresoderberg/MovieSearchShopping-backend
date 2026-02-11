using MB.Domain.Common;
using MB.Extensions;
using Microsoft.EntityFrameworkCore;

namespace MB.Domain.ValueObjects.Movie;

[Owned]
public sealed record MovieOverview : ValueObject
{
    private MovieOverview() { }
    private MovieOverview(string value) => Value = value;

    public string Value { get; }

    public static Result<MovieOverview?> CreateOptional(string? value)
    {
        if (value.MissingValue())
            return Result<MovieOverview?>.Ok(null);
        return Result<MovieOverview?>.Ok(new MovieOverview(value!.Trim()));
    }
}
