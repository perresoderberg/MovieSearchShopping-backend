using MB.Domain.Common;
using MB.Extensions;
using Microsoft.EntityFrameworkCore;

namespace MB.Domain.ValueObjects.Movie;

[Owned]
public sealed record MovieTitle : ValueObject
{
    private MovieTitle() { }
    private MovieTitle(string value) => Value = value;

    public string Value { get; }

    public static Result<MovieTitle> Create(string? value)
    {
        if (value.MissingValue())
            return Result<MovieTitle>.Fail(DomainErrors.EmptyValue(nameof(MovieTitle)));
        return Result<MovieTitle>.Ok(new MovieTitle(value!.Trim()));
    }
}
