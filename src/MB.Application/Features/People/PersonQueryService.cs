using MB.Application.Features.Movies.DTO;
using MB.Application.Features.Movies.Mappers;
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
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MB.Application.Features.People;

public class PersonQueryService : IPersonQueryService
{
    private readonly IExternalClient _client;
    private readonly IPersonReadRepository _personRepository;
    private readonly IPersonImageRepository _personImageRepository;
    private readonly IApplicationDbContext _context;
    private readonly ILogger<PersonQueryService> _logger;
    private readonly ICacheService _cacheService;

    public PersonQueryService(
        IExternalClient client,
        IPersonReadRepository personRepository,
        IApplicationDbContext context,
        ILogger<PersonQueryService> logger,
        ICacheService cacheService,
        IPersonImageRepository personImageRepository)
    {
        _client = client;
        _personRepository = personRepository;
        _context = context;
        _logger = logger;
        _cacheService = cacheService;
        _personImageRepository = personImageRepository;
    }

    public async Task<Result<PersonMoviesResponse>> GetMoviesAsync(PersonMoviesRequest request, CancellationToken ct)
    {
        _logger.Info<PersonQueryService>(nameof(GetMoviesAsync), "Start PersonId={PersonId}", request.PersonId);

        var idResult = PersonId.Create(request.PersonId);
        if (idResult.IsFailure)
        {
            _logger.Debug<PersonQueryService>(nameof(GetMoviesAsync), "Return failure code={Code} message={Message}", idResult.Error.Code, idResult.Error.Message);
            return Result<PersonMoviesResponse>.Fail(idResult.Error);
        }

        var result = await _client.GetPersonMoviesAsync(idResult.Value!, ct);
        if (result.IsFailure)
        {
            _logger.Debug<PersonQueryService>(nameof(GetMoviesAsync), "Return failure code={Code} message={Message}", result.Error.Code, result.Error.Message);
            return Result<PersonMoviesResponse>.Fail(result.Error);
        }

        List<MovieDetailsDto> movies = [.. result.Value!.Select(m => MovieDetailsMapper.ToDto(m))];
        _logger.Info<PersonQueryService>(nameof(GetMoviesAsync), "Done moviesCount={Count}", movies.Count);
        return Result<PersonMoviesResponse>.Ok(new PersonMoviesResponse(movies));
    }

    public async Task<Result<GetAllPeopleResponse>> GetAllAsync(GetAllPeopleRequest request, CancellationToken ct)
    {
        _logger.Info<PersonQueryService>(nameof(GetAllAsync), "Start PageNumber={PageNumber} PageSize={PageSize}", request.PageNumber, request.PageSize);

        var pageNumber = Math.Max(1, request.PageNumber);
        var pageSize = request.PageSize;

        var query = _context.People.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLowerInvariant();
            query = query.Where(p => p.Name.Value.ToLower().Contains(search));
        }

        var totalCount = await query.CountAsync(ct);

        var sortBy = (request.SortBy ?? "Name").Trim();
        var isDesc = string.Equals(request.SortDirection, "desc", StringComparison.OrdinalIgnoreCase);

        query = (sortBy.ToLowerInvariant(), isDesc) switch
        {
            ("popularity", true) => query.OrderByDescending(p => p.Popularity != null ? p.Popularity.Value : (double?)null),
            ("popularity", false) => query.OrderBy(p => p.Popularity != null ? p.Popularity.Value : (double?)null),

            ("id", true) => query.OrderByDescending(p => p.Id.Value),
            ("id", false) => query.OrderBy(p => p.Id.Value),

            ("gender", true) => query.OrderByDescending(p => p.Gender),
            ("gender", false) => query.OrderBy(p => p.Gender),

            (_, true) => query.OrderByDescending(p => p.Name.Value),
            (_, false) => query.OrderBy(p => p.Name.Value)
        };

        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new PersonListItemDto(
                p.Id.Value,
                p.Name.Value,
                (int)p.Gender,
                p.Popularity != null ? p.Popularity.Value : null,
                p.ProfilePath != null ? p.ProfilePath.Value : null))
            .ToListAsync(ct);

        var response = new GetAllPeopleResponse(items, totalCount);
        _logger.Info<PersonQueryService>(nameof(GetAllAsync), "Done TotalCount={TotalCount} Returned={Count}", totalCount, items.Count);
        return Result<GetAllPeopleResponse>.Ok(response);
    }
    public async Task<Result<PersonImagesResponse>> GetImagesAsync(PersonImagesRequest request, CancellationToken ct)
    {
        _logger.Info<PersonQueryService>(nameof(GetImagesAsync), "Start PersonId={PersonId}", request.PersonId);

        var idResult = PersonId.Create(request.PersonId);

        if (idResult.IsFailure)
        {
            _logger.Debug<PersonQueryService>(nameof(GetImagesAsync), "Return failure code={Code} message={Message}", idResult.Error.Code, idResult.Error.Message);
            return Result<PersonImagesResponse>.Fail(idResult.Error);
        }

        var personId = idResult.Value!;

        var images = await _personImageRepository
            .GetImagesForPersonAsync(personId, ct);

        var dtoList = images
            .Select(PersonImageMapper.ToDto)
            .ToList();

        _logger.Info<PersonQueryService>(
            nameof(GetImagesAsync),
            "Done imagesCount={Count}",
            dtoList.Count);

        return Result<PersonImagesResponse>.Ok(
            new PersonImagesResponse(dtoList));
    }
}