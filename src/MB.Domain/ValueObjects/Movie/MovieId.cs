using MB.Domain.Common;

namespace MB.Domain.ValueObjects.Movie;

public sealed record MovieId : ValueObject
{
    private MovieId(int value) => Value = value;

    public int Value { get; }

    public static Result<MovieId> Create(int value) =>
        value <= 0 ? Result<MovieId>.Fail(DomainErrors.OutOfRange(nameof(MovieId))) : Result<MovieId>.Ok(new MovieId(value));
}
