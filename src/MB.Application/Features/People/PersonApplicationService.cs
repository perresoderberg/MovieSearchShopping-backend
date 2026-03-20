using MB.Application.Cache;
using MB.Application.Features.People.DTO;
using MB.Application.Features.People.Mappers;
using MB.Application.Features.People.Requests;
using MB.Application.Features.People.Response;
using MB.Application.Interfaces.Caching;
using MB.Application.Interfaces.External;
using MB.Application.Interfaces.Persistence;
using MB.Application.Interfaces.Services;
using MB.Application.Logging;
using MB.Domain.Common;
using MB.Domain.ValueObjects.Person;
using Microsoft.Extensions.Logging;

namespace MB.Application.Features.People;

public sealed class PersonApplicationService : IPersonApplicationService
{
    private readonly IExternalClient _client;
    private readonly IPersonReadRepository _personReadRepository;
    private readonly IPersonImageRepository _personImageRepository;
    private readonly IPersonCommandService _personCommandService;
    private readonly IPersonQueryService _personQueryService;
    private readonly ICacheService _cache;
    private readonly ILogger<PersonApplicationService> _logger;

    public PersonApplicationService(
        IPersonReadRepository personReadRepository,
        IPersonImageRepository personImageRepository,
        IPersonCommandService personCommandService,
        ICacheService cache,
        ILogger<PersonApplicationService> logger,
        IExternalClient client,
        IPersonQueryService personQueryService)
    {
        _personReadRepository = personReadRepository;
        _personImageRepository = personImageRepository;
        _personCommandService = personCommandService;
        _cache = cache;
        _logger = logger;
        _client = client;
        _personQueryService = personQueryService;
    }

    public async Task<Result<PersonDetailsResponse>> GetDetailsAsync(PersonDetailsRequest request, CancellationToken ct)
    {
        var personIdResult = PersonId.Create(request.PersonId);

        if (personIdResult.IsFailure)
            return Result<PersonDetailsResponse>.Fail(personIdResult.Error);

        var personId = personIdResult.Value!;

        var cacheKeyResult = CacheKey.Create($"person-details:{personId.Value}");

        if (_cache.TryGetFromCache(cacheKeyResult, personId, out PersonDetailsDto? cached))
            return Result<PersonDetailsResponse>.Ok(new PersonDetailsResponse(cached));

        var person = await _personReadRepository.GetByIdAsync(personId, ct);

        bool needsRefresh =
            person == null ||
            person.Biography == null ||
            person.ImdbId == null;

        if (needsRefresh)
        {
            var syncResult = await _personCommandService.SyncPersonDetailsAsync(personId, ct);

            if (syncResult.IsFailure)
                return Result<PersonDetailsResponse>.Fail(syncResult.Error);

            person = await _personReadRepository.GetByIdAsync(personId, ct);

            if (person == null)
                return Result<PersonDetailsResponse>.Fail(
                    ErrorCodes.NotFound,
                    $"Person {personId.Value} could not be loaded.");
        }

        var dto = PersonDetailsMapper.ToDto(person);

        if (cacheKeyResult.IsSuccess)
            _cache.SetCache(cacheKeyResult.Value, dto, dto.Id);

        _logger.Info<PersonApplicationService>(nameof(GetDetailsAsync), "Done PersonId={PersonId}", dto.Id);

        return Result<PersonDetailsResponse>.Ok(new PersonDetailsResponse(dto));
    }

    public async Task<Result<PersonImagesResponse>> GetImagesAsync(PersonImagesRequest request, CancellationToken ct)
    {
        var idResult = PersonId.Create(request.PersonId);

        if (idResult.IsFailure)
            return Result<PersonImagesResponse>.Fail(idResult.Error);

        var personId = idResult.Value!;

        var exists = await _personImageRepository
            .ExistsForPerson(personId, ct);

        if (!exists)
        {
            var apiResult = await _client
                .GetPersonImagesAsync(personId, ct);

            if (apiResult.IsFailure)
                return Result<PersonImagesResponse>.Fail(apiResult.Error);

            await _personCommandService.SyncPersonImages(personId, apiResult.Value!.ToList(), ct);
        }

        return await _personQueryService.GetImagesAsync(request, ct);
    }
}
