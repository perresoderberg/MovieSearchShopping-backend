using MB.Domain.Common;

namespace MB.Domain.ValueObjects.Movie;
public readonly record struct MovieId
{
    public int Value { get; }

    private MovieId(int value)
    {
        Value = value;
    }

    public static Result<MovieId> Create(int value) =>
        value <= 0 ? Result<MovieId>.Fail(DomainErrors.OutOfRange(nameof(MovieId))) : Result<MovieId>.Ok(new MovieId(value));
}
