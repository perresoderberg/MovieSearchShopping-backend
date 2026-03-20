using MB.Domain.Entities;
using MB.Domain.Models;
using MB.Infrastructure.Database;

namespace MB.Presentation.IntegrationTests.Data;

public static class SeedData
{
    public static void Seed(ApplicationDbContext context)
    {
        // Clear existing data
        context.MoviePeople.RemoveRange(context.MoviePeople);
        context.MovieReviews.RemoveRange(context.MovieReviews);
        context.Movies.RemoveRange(context.Movies);
        context.People.RemoveRange(context.People);
        context.SaveChanges();

        // Add movies
        var movies = TestData.GetMovies();
        context.Movies.AddRange(movies);
        context.SaveChanges();

        // Add persons (actors)
        var persons = new List<Person>();
        
        // Create persons for cast members
        var castForTitanic = TestData.GetCastForMovie(597);
        var castForFightClub = TestData.GetCastForMovie(550);
        List<MovieCreditModel> allCast = [.. castForTitanic, .. castForFightClub];

        foreach (var cast in allCast)
        {
            var personResult = Person.Create(cast.PersonId, cast.Name, cast.Gender, cast.Popularity, cast.ProfilePath,
                null, null, null, null, null, cast.Department);
            if (personResult.IsSuccess)
            {
                persons.Add(personResult.Value!);
            }
        }

        context.People.AddRange(persons);
        context.SaveChanges();

        // Add MoviePerson connections (cast)
        var moviePersons = new List<MoviePerson>();
        
        // Titanic cast connections
        foreach (var cast in castForTitanic)
        {
            var movie = movies.First(m => m.Id.Value == 597);
            var person = persons.First(p => p.Id.Value == cast.PersonId.Value);
            var mpResult = MoviePerson.Create(movie.Id, person.Id, cast.Character, cast.CreditId, cast.Department);
            if (mpResult.IsSuccess)
            {
                moviePersons.Add(mpResult.Value!);
            }
        }

        // Fight Club cast connections
        foreach (var cast in castForFightClub)
        {
            var movie = movies.First(m => m.Id.Value == 550);
            var person = persons.First(p => p.Id.Value == cast.PersonId.Value);
            var mpResult = MoviePerson.Create(movie.Id, person.Id, cast.Character, cast.CreditId, cast.Department);
            if (mpResult.IsSuccess)
            {
                moviePersons.Add(mpResult.Value!);
            }
        }

        context.MoviePeople.AddRange(moviePersons);
        context.SaveChanges();

        // Add reviews
        var reviewsForTitanic = TestData.GetReviewsForMovie(597);
        var reviewsForFightClub = TestData.GetReviewsForMovie(550);
        List<MovieReview> allReviews = [.. reviewsForTitanic, .. reviewsForFightClub];

        context.MovieReviews.AddRange(allReviews);
        context.SaveChanges();
    }

    public static void Reset(ApplicationDbContext context)
    {
        // Delete in dependency order
        context.MoviePeople.RemoveRange(context.MoviePeople);
        context.MovieReviews.RemoveRange(context.MovieReviews);
        context.Movies.RemoveRange(context.Movies);
        context.People.RemoveRange(context.People);
        context.SaveChanges();
    }

    public static void ResetAndSeed(ApplicationDbContext context)
    {
        Reset(context);
        Seed(context);
    }
}
