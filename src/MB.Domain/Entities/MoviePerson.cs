using MB.Domain.Common;
using MB.Domain.ValueObjects;
using MB.Domain.ValueObjects.Movie;
using MB.Domain.ValueObjects.Person;

namespace MB.Domain.Entities;

public sealed record class MoviePerson
{
    private MoviePerson()
    {
        MovieId = null!;
        PersonId = null!;
        CreditId = null!;
    }

    private MoviePerson(
        MovieId movieId,
        PersonId personId,
        CharacterName? character,
        CreditId creditId)
    {
        MovieId = movieId;
        PersonId = personId;
        Character = character;
        CreditId = creditId;
    }

    public MovieId MovieId { get; private set; }
    public PersonId PersonId { get; private set; }
    public CharacterName? Character { get; private set; }
    public CreditId CreditId { get; private set; }

    public static Result<MoviePerson> Create(
        MovieId movieId,
        PersonId personId,
        CharacterName? character,
        CreditId creditId)
    {
        if (movieId is null || personId is null || creditId is null)
        {
            return Result<MoviePerson>.Fail(DomainErrors.NullValue(nameof(MoviePerson)));
        }

        return Result<MoviePerson>.Ok(new MoviePerson(movieId, personId, character, creditId));
    }
}
