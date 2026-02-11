using MB.Domain.Entities;
using MB.Domain.Enums;
using MB.Domain.Models;
using MB.Domain.ValueObjects;
using MB.Domain.ValueObjects.Movie;
using MB.Domain.ValueObjects.Person;
using MB.Domain.ValueObjects.Review;

namespace MB.Presentation.IntegrationTests.Data;

public static class TestData
{
    // Movie IDs (20 movies)
    public static readonly int[] MovieIds = 
    {
        597, 550, 13, 155, 238, 424, 497, 680, 598, 603,
        120, 121, 122, 123, 124, 125, 126, 127, 128, 129
    };

    // Person IDs (actors/people)
    public static readonly int[] PersonIds = 
    {
        6193,  // Leonardo DiCaprio
        204,   // Kate Winslet
        287,   // Brad Pitt
        514,   // Edward Norton
        1892,  // Matt Damon
        3894,  // Christian Bale
        6384,  // Keanu Reeves
        1245,  // Scarlett Johansson
        10297, // Matthew McConaughey
        3223,  // Robert Downey Jr.
        1461,  // George Clooney
        2231,  // Samuel L. Jackson
        8691,  // Chris Hemsworth
        16828, // Chris Evans
        1136,  // Christian Slater
        8784,  // Daniel Craig
        2524,  // Tom Hardy
        18897, // Ryan Gosling
        72129, // Jennifer Lawrence
        10990  // Emma Stone
    };

    // Review IDs
    public static readonly string[] ReviewIds = 
    {
        "5010553819c2952d1b000451",
        "63ef88b95cc11d0086123924",
        "5a43e33c0e0a2642130031c0",
        "615d41dc8917e5008dfe1919",
        "5d4ec55c18b80300176b4001",
        "5f3c912a99c9fa0036b9ec61",
        "60ab3ea4efb25c002934a04c",
        "621a0fcb7e553c004523bc52",
        "63b7e89d7c3e9800a732e1ab",
        "644f2ae3c4bca400c5ed9d42"
    };

    public static List<Movie> GetMovies()
    {
        var movies = new List<Movie>();

        // Movie 1: Titanic (597)
        movies.Add(CreateMovie(597, "Titanic", 
            "A seventeen-year-old aristocrat falls in love with a kind but poor artist aboard the luxurious, ill-fated R.M.S. Titanic.",
            "https://www.titanicmovie.com", new DateOnly(1997, 12, 19), 194, 
            "Nothing on Earth could come between them.", 7.9, 25000, 85.5, "en", 200000000, "/9xjZS2rlVxm8SFx8kPC3aIGCOYQ.jpg", 2187463944));

        // Movie 2: Fight Club (550)
        movies.Add(CreateMovie(550, "Fight Club",
            "A ticking-time-bomb insomniac and a slippery soap salesman channel primal male aggression into a shocking new form of therapy.",
            "http://www.foxmovies.com/movies/fight-club", new DateOnly(1999, 10, 15), 139,
            "Mischief. Mayhem. Soap.", 8.4, 27000, 63.8, "en", 63000000, "/pB8BM7pdSp6B6Ih7QZ4DrQ3PmJK.jpg", 100853753));

        // Movie 3: The Matrix (13)
        movies.Add(CreateMovie(13, "The Matrix",
            "A computer hacker learns from mysterious rebels about the true nature of his reality and his role in the war against its controllers.",
            "http://www.warnerbros.com/matrix", new DateOnly(1999, 3, 31), 136,
            "Free your mind.", 8.2, 23000, 61.3, "en", 63000000, "/f89U3ADr1oiB1s9GkdPOEpXUk5H.jpg", 465343787));

        // Movie 4: The Dark Knight (155)
        movies.Add(CreateMovie(155, "The Dark Knight",
            "Batman raises the stakes in his war on crime with the help of Lt. Jim Gordon and District Attorney Harvey Dent.",
            "http://thedarkknight.warnerbros.com/", new DateOnly(2008, 7, 18), 152,
            "Why So Serious?", 9.0, 31000, 123.2, "en", 185000000, "/qJ2tW6WMUDux911r6m7haRef0WH.jpg", 1004558444));

        // Movie 5: The Godfather (238)
        movies.Add(CreateMovie(238, "The Godfather",
            "The aging patriarch of an organized crime dynasty transfers control of his clandestine empire to his reluctant son.",
            "http://www.thegodfather.com/", new DateOnly(1972, 3, 24), 175,
            "An offer you can't refuse.", 8.7, 18500, 145.2, "en", 6000000, "/3bhkrj58Vtu7enYsRolD1fZdja1.jpg", 245066411));

        // Movie 6: Inception (424)
        movies.Add(CreateMovie(424, "Inception",
            "A thief who steals corporate secrets through the use of dream-sharing technology is given the inverse task of planting an idea.",
            "http://inceptionmovie.warnerbros.com/", new DateOnly(2010, 7, 16), 148,
            "Your mind is the scene of the crime.", 8.4, 34000, 91.7, "en", 160000000, "/9gk7adHYeDvHkCSEqAvQNLV5Uge.jpg", 829895144));

        // Movie 7: The Shawshank Redemption (497)
        movies.Add(CreateMovie(497, "The Shawshank Redemption",
            "Two imprisoned men bond over a number of years, finding solace and eventual redemption through acts of common decency.",
            "https://www.warnerbros.com/movies/shawshank-redemption", new DateOnly(1994, 9, 23), 142,
            "Fear can hold you prisoner. Hope can set you free.", 8.7, 26000, 93.4, "en", 25000000, "/q6y0Go1tsGEsmtFryDOJo3dEmqu.jpg", 28341469));

        // Movie 8: Pulp Fiction (680)
        movies.Add(CreateMovie(680, "Pulp Fiction",
            "The lives of two mob hitmen, a boxer, a gangster and his wife intertwine in four tales of violence and redemption.",
            "https://www.miramax.com/movie/pulp-fiction/", new DateOnly(1994, 10, 14), 154,
            "You won't know the facts until you've seen the fiction.", 8.5, 27000, 140.9, "en", 8000000, "/fIE3lAGcZDV1G6XM5KmuWnNsPp1.jpg", 213928762));

        // Movie 9: The Lord of the Rings: The Fellowship of the Ring (598)
        movies.Add(CreateMovie(598, "The Lord of the Rings: The Fellowship of the Ring",
            "A meek Hobbit from the Shire and eight companions set out on a journey to destroy the powerful One Ring.",
            "http://www.lordoftherings.net/", new DateOnly(2001, 12, 19), 178,
            "One ring to rule them all.", 8.4, 24000, 148.2, "en", 93000000, "/6oom5QYQ2yQTMJIbnvbkBL9cHo6.jpg", 871368364));

        // Movie 10: Forrest Gump (603)
        movies.Add(CreateMovie(603, "Forrest Gump",
            "The presidencies of Kennedy and Johnson, the Vietnam War, the Watergate scandal unfold from the perspective of an Alabama man.",
            "https://www.paramountmovies.com/movies/forrest-gump", new DateOnly(1994, 7, 6), 142,
            "The world will never be the same once you've seen it through the eyes of Forrest Gump.", 8.8, 25000, 71.3, "en", 55000000, "/arw2vcBveWOVZr6pxd9XTd1TdQa.jpg", 678226133));

        // Movie 11-20: Additional movies for comprehensive testing
        movies.Add(CreateMovie(120, "The Good, the Bad and the Ugly",
            "A bounty hunting scam joins two men in an uneasy alliance against a third in a race to find a fortune in gold.",
            "", new DateOnly(1966, 12, 23), 178,
            "For three men the Civil War wasn't hell. It was practice.", 8.8, 7200, 42.1, "en", 1200000, "/bX2xnavhMYjWDoZp1VM6VnU1xwe.jpg", 38900000));

        movies.Add(CreateMovie(121, "The Dark Knight Rises",
            "Eight years after the Joker's reign of anarchy, Batman is forced from exile to save Gotham City.",
            "http://www.thedarkknightrises.com/", new DateOnly(2012, 7, 20), 165,
            "The Legend Ends.", 8.0, 19000, 112.3, "en", 250000000, "/hr0L2aueqlP2BYUblTTjmtn0hw4.jpg", 1081041287));

        movies.Add(CreateMovie(122, "Interstellar",
            "A team of explorers travel through a wormhole in space in an attempt to ensure humanity's survival.",
            "http://www.interstellarmovie.net/", new DateOnly(2014, 11, 7), 169,
            "Mankind was born on Earth. It was never meant to die here.", 8.6, 32000, 703.2, "en", 165000000, "/gEU2QniE6E77NI6lCU6MxlNBvIx.jpg", 677471339));

        movies.Add(CreateMovie(123, "Gladiator",
            "A former Roman General sets out to exact vengeance against the corrupt emperor who murdered his family.",
            "https://www.dreamworks.com/movies/gladiator", new DateOnly(2000, 5, 5), 155,
            "What we do in life echoes in eternity.", 8.5, 15000, 135.7, "en", 103000000, "/ty8TGRuvJLPUmAR1H1nRIsgwvim.jpg", 460583960));

        movies.Add(CreateMovie(124, "The Departed",
            "An undercover cop and a mole in the police attempt to identify each other while infiltrating an Irish gang in Boston.",
            "https://www.warnerbros.com/movies/departed", new DateOnly(2006, 10, 6), 151,
            "Cops or Criminals. When you're facing a loaded gun, what's the difference?", 8.5, 13000, 179.8, "en", 90000000, "/nT97ifVT2J1yMQmeq20Qblg61T.jpg", 291465034));

        movies.Add(CreateMovie(125, "The Prestige",
            "After a tragic accident, two stage magicians engage in a battle to create the ultimate illusion.",
            "https://www.theprestige.com/", new DateOnly(2006, 10, 20), 130,
            "Are you watching closely?", 8.5, 14000, 186.3, "en", 40000000, "/tRNlZbgNCNOpLpbPEz5L8G8A0JN.jpg", 109676311));

        movies.Add(CreateMovie(126, "The Lion King",
            "Lion prince Simba and his father are targeted by his bitter uncle.",
            "https://movies.disney.com/the-lion-king", new DateOnly(1994, 6, 24), 88,
            "Life's greatest adventure is finding your place in the Circle of Life.", 8.5, 16000, 98.6, "en", 45000000, "/sKCr78MXSLixwmZ8DyJLrpMsd15.jpg", 968483777));

        movies.Add(CreateMovie(127, "The Silence of the Lambs",
            "A young FBI cadet must receive the help of an incarcerated and manipulative cannibal killer.",
            "https://www.mgm.com/movies/the-silence-of-the-lambs", new DateOnly(1991, 2, 14), 118,
            "A census taker once tried to test me.", 8.6, 14000, 145.2, "en", 19000000, "/uS9m8OBk1A8eM9I042bx8XXpqAq.jpg", 272742922));

        movies.Add(CreateMovie(128, "Saving Private Ryan",
            "Following the Normandy Landings, a group of U.S. soldiers go behind enemy lines.",
            "https://www.dreamworks.com/movies/saving-private-ryan", new DateOnly(1998, 7, 24), 169,
            "The mission is a man.", 8.6, 13000, 271.2, "en", 70000000, "/uqx37cS8cpHg8U35f9U5IBlrCV3.jpg", 482349603));

        movies.Add(CreateMovie(129, "Schindler's List",
            "In German-occupied Poland during World War II, industrialist Oskar Schindler gradually becomes concerned for his Jewish workforce.",
            "https://www.universalpictures.com/movies/schindlers-list", new DateOnly(1993, 12, 15), 195,
            "Whoever saves one life, saves the world entire.", 8.9, 13000, 252.6, "en", 22000000, "/sF1U4EUQS8YHUYjNl3pMGNIQyr0.jpg", 322161245));

        return movies;
    }

    private static Movie CreateMovie(int id, string title, string overview, string? homepage, 
        DateOnly releaseDate, int runtime, string tagline, double voteAverage, long voteCount, 
        double popularity, string language, long budget, string posterPath, long revenue)
    {
        var movieId = MovieId.Create(id).Value!;
        var movieTitle = MovieTitle.Create(title).Value!;
        var movieOverview = MovieOverview.CreateOptional(overview).Value;
        var homepageUrl = UrlValue.CreateOptional(homepage).Value;
        var releaseDateValue = ReleaseDate.CreateOptional(releaseDate).Value;
        var runtimeValue = RuntimeMinutes.CreateOptional(runtime).Value;
        var taglineValue = Tagline.CreateOptional(tagline).Value;
        var voteAverageValue = VoteAverage.CreateOptional((decimal)voteAverage).Value;
        var voteCountValue = VoteCount.CreateOptional((int)voteCount).Value;
        var popularityValue = PopularityScore.CreateOptional(popularity).Value;
        var languageCode = LanguageCode.Create(language).Value!;
        var budgetValue = MoneyAmount.CreateOptional(budget).Value;
        var posterPathValue = ImagePath.CreateOptional(posterPath).Value;
        var revenueValue = MoneyAmount.CreateOptional(revenue).Value;

        return Movie.Create(movieId, movieTitle, movieOverview, homepageUrl, releaseDateValue,
            runtimeValue, taglineValue, voteAverageValue, voteCountValue, popularityValue,
            languageCode, budgetValue, posterPathValue, revenueValue).Value!;
    }

    public static List<MovieCastMember> GetCastForMovie(int movieId) => movieId switch
    {
        // Titanic
        597 => 
        [
            CreateCastMember(6193, Gender.Male, "Leonardo DiCaprio", 0.95, 
                "/wo2hJpn04vbtmh0B9utCFdsQhxM.jpg", "Jack Dawson", "52fe4245c3a36847f80114bf", DepartmentType.Acting),
            CreateCastMember(204, Gender.Female, "Kate Winslet", 0.89,
                "/9xDnfZrWhM67wJlQJEsOOjQzDUQ.jpg", "Rose DeWitt Bukater", "52fe4245c3a36847f80114c1", DepartmentType.Acting)
        ],

        // Fight Club
        550 => 
        [
            CreateCastMember(287, Gender.Male, "Brad Pitt", 0.92,
                "/cckcYc2v0yh1tc9QjRelptcOBko.jpg", "Tyler Durden", "52fe4250c3a36847f8024f49", DepartmentType.Acting),
            CreateCastMember(514, Gender.Male, "Edward Norton", 0.88,
                "/5XBzD5WuTyVQZeS4VI25z2moMeY.jpg", "The Narrator", "52fe4250c3a36847f8024f3d", DepartmentType.Acting)
        ],

        _ => []
    };

    private static MovieCastMember CreateCastMember(int id, Gender gender, string name, 
        double popularity, string? profilePath, string? character, string creditId, DepartmentType department)
    {
        var personId = PersonId.Create(id).Value!;
        var personName = PersonName.Create(name).Value!;
        var popularityScore = PopularityScore.CreateOptional(popularity).Value;
        var imagePath = ImagePath.CreateOptional(profilePath).Value;
        var characterName = CharacterName.CreateOptional(character).Value;
        var credit = CreditId.Create(creditId).Value!;

        return new MovieCastMember(personId, gender, personName, popularityScore, imagePath, characterName, credit, department);
    }

    public static List<MovieReview> GetReviewsForMovie(int movieId) => movieId switch
    {
        // Titanic
        597 =>
        [
            MovieReview.Create(
                ReviewId.Create(ReviewIds[0]).Value!,
                MovieId.Create(movieId).Value!,
                ReviewAuthor.Create("John Chard").Value!,
                RatingScore.CreateOptional(9).Value,
                ReviewContent.Create("Beautiful Romance - Tragedy Unbound. Titanic is far from flawless...").Value!
            ).Value!,
            MovieReview.Create(
                ReviewId.Create(ReviewIds[1]).Value!,
                MovieId.Create(movieId).Value!,
                ReviewAuthor.Create("CinemaSerf").Value!,
                RatingScore.CreateOptional(7).Value,
                ReviewContent.Create("Set around the ill-fated maiden voyage of the RMS Titanic...").Value!
            ).Value!
        ],

        // Fight Club
        550 =>
        [
            MovieReview.Create(
                ReviewId.Create(ReviewIds[2]).Value!,
                MovieId.Create(movieId).Value!,
                ReviewAuthor.Create("MovieFan").Value!,
                RatingScore.CreateOptional(10).Value,
                ReviewContent.Create("An absolute masterpiece of modern cinema.").Value!
            ).Value!
        ],

        _ => []
    };

    public static ReviewDetails GetReviewDetails(string reviewId)
    {
        var id = ReviewId.Create(reviewId).Value!;
        var avatarPath = ImagePath.CreateOptional("/utEXl2EDiXBK6f41wCLsvprvMg4.jpg").Value;
        var url = UrlValue.CreateOptional("https://www.themoviedb.org/review/" + reviewId).Value!;

        return new ReviewDetails(id, avatarPath, url);
    }

    public static List<Movie> GetMoviesForPerson(int personId)
    {
        var movies = GetMovies();

        return personId switch
        {
            // Leonardo DiCaprio - Titanic and Inception
            6193 => [.. movies.Where(m => m.Id.Value is 597 or 424)],
            
            // Kate Winslet - Titanic
            204 => [.. movies.Where(m => m.Id.Value == 597)],
            
            // Brad Pitt - Fight Club
            287 => [.. movies.Where(m => m.Id.Value == 550)],
            
            _ => []
        };
    }

    public static List<PersonImage> GetImagesForPerson(int personId) => personId switch
    {
        // Leonardo DiCaprio
        6193 =>
        [
            new PersonImage(
                PixelSizeHeight.Create(857).Value!,
                PixelSizeWidth.Create(571).Value!,
                ImagePath.CreateOptional("/iqPBAdsFdAVCdahQM29kTG6UgD7.jpg").Value!
            ),
            new PersonImage(
                PixelSizeHeight.Create(1563).Value!,
                PixelSizeWidth.Create(1042).Value!,
                ImagePath.CreateOptional("/wo2hJpn04vbtmh0B9utCFdsQhxM.jpg").Value!
            )
        ],

        // Kate Winslet
        204 =>
        [
            new PersonImage(
                PixelSizeHeight.Create(1500).Value!,
                PixelSizeWidth.Create(1000).Value!,
                ImagePath.CreateOptional("/9xDnfZrWhM67wJlQJEsOOjQzDUQ.jpg").Value!
            )
        ],

        _ => []
    };
}
