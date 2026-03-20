using MB.Application.Features.Movies.Requests;
using MB.Application.Features.Movies.Response;
using MB.Domain.Common;

namespace MB.Application.Interfaces.Services;

public interface IMovieQueryService
{
    Task<Result<SearchMoviesResponse>> SearchAsync(SearchMoviesRequest request, CancellationToken ct);
    Task<Result<GetAllMoviesResponse>> GetAllAsync(GetAllMoviesRequest request, CancellationToken ct);
    Task<Result<MovieCreditResponse>> GetCreditAsync(MovieCastRequest request, CancellationToken tc);
    Task<Result<MovieReviewsResponse>> GetReviewsAsync(MovieReviewsRequest request, CancellationToken ct);




}