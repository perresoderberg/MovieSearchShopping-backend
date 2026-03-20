using MB.Domain.ValueObjects.Movie;
using MB.Domain.ValueObjects.MoviePerson;
using MB.Domain.ValueObjects.Person;
using MB.Domain.ValueObjects.Review;
using MB.Domain.ValueObjects.User;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace MB.Infrastructure.Database.Converters;

public sealed class MovieIdConverter
    : ValueConverter<MovieId, int>
{
    public MovieIdConverter()
        : base(
            id => id.Value,
            value => MovieId.Create(value).Value)
    { }
}

public sealed class PersonIdConverter
    : ValueConverter<PersonId, int>
{
    public PersonIdConverter()
        : base(
            id => id.Value,
            value => PersonId.Create(value).Value)
    { }
}

public sealed class UserIdConverter
    : ValueConverter<UserId, Guid>
{
    public UserIdConverter()
        : base(
            id => id.Value,
            value => UserId.Create(value).Value)
    { }
}

public sealed class ReviewIdConverter
    : ValueConverter<ReviewId, string>
{
    public ReviewIdConverter()
        : base(
            id => id.Value,
            value => ReviewId.Create(value).Value)
    { }
}

public sealed class CreditIdConverter
    : ValueConverter<CreditId, string>
{
    public CreditIdConverter()
        : base(
            id => id.Value,
            value => CreditId.Create(value).Value)
    { }
}