using MB.Application.Interfaces.External;
using MB.Application.Interfaces.Services;
using MB.Application.Logging;
using MB.Domain.Common;
using MB.Domain.ValueObjects.Person;
using Microsoft.Extensions.Logging;

namespace MB.Application.Features.People.Images;

public sealed class PersonImagesService : IPersonImagesService
{
    private readonly IMovieExternalClient _client;
    private readonly ILogger<PersonImagesService> _logger;

    public PersonImagesService(IMovieExternalClient client, ILogger<PersonImagesService> logger)
    {
        _client = client;
        _logger = logger;
    }

    public async Task<Result<PersonImagesResponse>> GetImagesAsync(PersonImagesRequest request, CancellationToken cancellationToken)
    {

        _logger.Info<PersonImagesService>(nameof(GetImagesAsync), "Start PersonId={PersonId}", request.PersonId);

        var idResult = PersonId.Create(request.PersonId);
        if (idResult.IsFailure)
        {
            _logger.Debug<PersonImagesService>(nameof(GetImagesAsync), "Return failure code={Code} message={Message}", idResult.Error.Code, idResult.Error.Message);
            return Result<PersonImagesResponse>.Fail(idResult.Error);
        }

        var result = await _client.GetPersonImagesAsync(idResult.Value!, cancellationToken);
        if (result.IsFailure)
        {
            _logger.Debug<PersonImagesService>(nameof(GetImagesAsync), "Return failure code={Code} message={Message}", result.Error.Code, result.Error.Message);
            return Result<PersonImagesResponse>.Fail(result.Error);
        }

        List<PersonImageDto> images = [.. result.Value!.Select(PersonImageMapper.ToDto)];
        _logger.Info<PersonImagesService>(nameof(GetImagesAsync), "Done imagesCount={Count}", images.Count);
        return Result<PersonImagesResponse>.Ok(new PersonImagesResponse(images));
    }
}
