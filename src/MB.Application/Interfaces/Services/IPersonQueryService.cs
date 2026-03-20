using MB.Application.Features.People.Requests;
using MB.Application.Features.People.Response;
using MB.Domain.Common;

namespace MB.Application.Interfaces.Services;

public interface IPersonQueryService
{
    Task<Result<PersonMoviesResponse>> GetMoviesAsync(PersonMoviesRequest request, CancellationToken ct);
    Task<Result<GetAllPeopleResponse>> GetAllAsync(GetAllPeopleRequest request, CancellationToken ct);
    Task<Result<PersonImagesResponse>> GetImagesAsync(PersonImagesRequest request, CancellationToken ct);
}
