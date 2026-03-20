using MB.Domain.Entities;

namespace MB.Application.External;

/// <summary>Result of fetching movie details from external API (movie + genre ids for upsert).</summary>
public sealed record GetMovieDetailsResult(Movie Movie, IReadOnlyList<int> GenreIds);
