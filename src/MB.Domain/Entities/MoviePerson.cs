using MB.Domain.Common;
using MB.Domain.Enums;
using MB.Domain.ValueObjects.Movie;
using MB.Domain.ValueObjects.MoviePerson;
using MB.Domain.ValueObjects.Person;

namespace MB.Domain.Entities;

public sealed record class MoviePerson
{
    private MoviePerson()
    {
        MovieId = default!;
        PersonId = default!;
        CreditId = default!;
    }

    private MoviePerson(
        MovieId movieId,
        PersonId personId,
        CharacterName? character,
        CreditId creditId,
        DepartmentType? department)
    {
        MovieId = movieId;
        PersonId = personId;
        Character = character;
        CreditId = creditId;
        Department = department;
    }

    public MovieId MovieId { get; private set; }
    public PersonId PersonId { get; private set; }
    public CreditId CreditId { get; private set; }
    public Person Person { get; private set; } = null!;
    public CharacterName? Character { get; private set; }
    public DepartmentType? Department { get; private set; }

    public static Result<MoviePerson> Create(
        MovieId movieId,
        PersonId personId,
        CharacterName? character,
        CreditId creditId,
        DepartmentType? department)
    {
        if (movieId == default || personId == default || creditId == default)
        {
            return Result<MoviePerson>.Fail(DomainErrors.NullValue(nameof(MoviePerson)));
        }

        return Result<MoviePerson>.Ok(new MoviePerson(movieId, personId, character, creditId, department));
    }
}
