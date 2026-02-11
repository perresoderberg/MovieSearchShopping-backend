using MB.Domain.Entities;

namespace MB.Application.Features.Movies.Common;

public static class MovieDetailsMapper
{
    public static MovieDetailsDto ToDto(Movie movie, IReadOnlyList<MovieGenreDto>? genres = null) =>
        new(
            movie.Id.Value,
            movie.Title.Value,
            movie.Overview?.Value,
            movie.Homepage?.Value.ToString(),
            movie.ReleaseDate?.Value.ToString("yyyy-MM-dd"),
            movie.Runtime?.Value,
            movie.Tagline?.Value,
            movie.VoteAverage?.Value,
            movie.VoteCount?.Value,
            movie.Popularity?.Value,
            movie.OriginalLanguage.Value,
            movie.Budget?.Value,
            movie.PosterPath?.Value,
            movie.Revenue?.Value,
            movie.ImdbId?.Value,
            movie.OriginalCountry?.Value,
            genres ?? []);
}
