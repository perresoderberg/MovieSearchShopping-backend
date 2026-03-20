using MB.Application.Features.Movies.DTO;
using MB.Domain.Entities;

namespace MB.Application.Features.Movies.Mappers;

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
            movie.Popularity is { Value: var popularity } ? Math.Round(popularity, 1) : null,
            movie.OriginalLanguage.Value,
            movie.Budget is { Value: var budget } ? Math.Round(budget / 1_000_000m, 1) : null,
            movie.PosterPath?.Value,
            movie.Revenue is { Value: var revenue } ? Math.Round(revenue / 1_000_000m, 1) : null,
            movie.ImdbId?.Value,
            movie.OriginalCountry?.Value,
            genres ?? [],
            movie.RowVersion,
            movie.LastModifiedUtc);
}
