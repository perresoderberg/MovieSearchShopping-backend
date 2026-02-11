using MB.Application.Features.Genres;
using MB.Domain.Common;

namespace MB.Application.Interfaces.Services;

public interface IGenresListService
{
    Task<Result<GetAllGenresResponse>> GetAllAsync(CancellationToken cancellationToken);
}
