using MB.Application.Features.Movies.Requests;

namespace MB.Application.Features.People.Commands;

public sealed record UpdateMovieCommand(int MovieId, UpdateMovieRequest Request, string? ETag);
