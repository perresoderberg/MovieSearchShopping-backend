using MB.Application.Features.People.List;
using MB.Domain.Common;

namespace MB.Application.Interfaces.Services;

public interface IPeopleListService
{
    Task<Result<GetAllPeopleResponse>> GetAllAsync(GetAllPeopleRequest request, CancellationToken cancellationToken);
}
