using MB.Application.Features.People.Mappers;
using MB.Application.Interfaces.External;
using MB.Application.Interfaces.Persistence;
using MB.Application.Interfaces.Services;
using MB.Application.Logging;
using MB.Domain.Common;
using MB.Domain.Models;
using MB.Domain.ValueObjects.Person;
using Microsoft.Extensions.Logging;

namespace MB.Application.Features.People;

public class PersonCommandService : IPersonCommandService
{
    private readonly IExternalClient _client;
    private readonly IPersonWriteRepository _personWriteRepository;
    private readonly IPersonReadRepository _personReadRepository;
    private readonly IPersonImageRepository _personImageRepository;

    private readonly IApplicationDbContext _context;
    private readonly ILogger<PersonCommandService> _logger;
    public PersonCommandService(
        IExternalClient client,
        IPersonWriteRepository personWriteRepository,
        IApplicationDbContext context,
        ILogger<PersonCommandService> logger,
        IPersonImageRepository personImageRepository,
        IPersonReadRepository personReadRepository)
    {
        _client = client;
        _personWriteRepository = personWriteRepository;
        _context = context;
        _logger = logger;
        _personImageRepository = personImageRepository;
        _personReadRepository = personReadRepository;
    }

    public async Task<Result> SyncPersonDetailsAsync(PersonId personId, CancellationToken ct)
    {
        _logger.Info<PersonCommandService>(nameof(SyncPersonDetailsAsync), "Fetching person {PersonId} from external API", personId.Value);

        var apiResult = await _client.GetPersonDetailsAsync(personId, ct);

        if (apiResult.IsFailure)
        {
            return Result.Fail(apiResult.Error);
        }

        var apiPerson = apiResult.Value!;

        await _personWriteRepository.UpsertPersonAsync(apiPerson, ct);

        await _context.SaveChangesAsync(ct);

        _logger.Info<PersonCommandService>(nameof(SyncPersonDetailsAsync), "Person {PersonId} synced successfully", personId.Value);

        return Result.Ok();
    }
    public async Task SyncPersonImages(PersonId personId, List<PersonImageModel> images, CancellationToken ct)
    {
        if (!await _personReadRepository.ExistsAsync(personId, ct)) 
        {
            await _personWriteRepository.InsertPersonPlaceholderAsync(personId, ct);
        }

        foreach (var image in images.Take(Constants.NUMBER_OF_IMAGES_PER_PERSON))
        {
            var entity = PersonImageMapper.ToEntity(personId, image);

            await _personImageRepository.UpsertImageAsync(entity, ct);
        }

        await _context.SaveChangesAsync(ct);
    }
    public async Task<Result<List<PersonImageModel>>> FetchAndPersistImagesAsync(PersonId personId, CancellationToken ct)
    {
        var result = await _client.GetPersonImagesAsync(personId, ct);

        if (result.IsFailure)
            return Result<List<PersonImageModel>>.Fail(result.Error);

        var images = result.Value!.ToList();

        foreach (var image in images.Take(Constants.NUMBER_OF_IMAGES_PER_PERSON))
        {
            var entity = PersonImageMapper.ToEntity(personId, image);

            await _personImageRepository.UpsertImageAsync(entity, ct);
        }

        await _context.SaveChangesAsync(ct);

        return Result<List<PersonImageModel>>.Ok(images);
    }
    public async Task<Result> DeleteAsync(int personId, CancellationToken ct)
    {
        var idResult = PersonId.Create(personId);

        if (idResult.IsFailure)
            return Result.Fail(idResult.Error);

        await _personWriteRepository.DeleteAsync(idResult.Value!, ct);

        await _context.SaveChangesAsync(ct);

        return Result.Ok();
    }
}
