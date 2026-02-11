using MB.Application.Features.People.Images;
using MB.Application.Features.People.List;
using MB.Application.Features.People.Movies;
using MB.Application.Interfaces.Services;
using MB.Application.Logging;
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace MB.Presentation.Controllers;

[ApiVersion("1.0")]
[Route("api/people")]
public sealed class PeopleController : ApiControllerBase
{
    private readonly IPersonMoviesService _moviesService;
    private readonly IPersonImagesService _imagesService;
    private readonly IPeopleListService _listService;
    private readonly ILogger<PeopleController> _logger;

    public PeopleController(IPersonMoviesService moviesService, IPersonImagesService imagesService, IPeopleListService listService, ILogger<PeopleController> logger)
    {
        _moviesService = moviesService;
        _imagesService = imagesService;
        _listService = listService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAllPeopleRequest request, CancellationToken cancellationToken)
    {
        _logger.Info<PeopleController>(nameof(GetAll), "Request {@Request}", request);
        var result = await _listService.GetAllAsync(request, cancellationToken);
        _logger.Info<PeopleController>(nameof(GetAll), "Result success={IsSuccess}", result.IsSuccess);
        return HandleResult(result);
    }

    [HttpGet("{personId:int}/movies")]
    public async Task<IActionResult> GetMovies([FromRoute] int personId, CancellationToken cancellationToken)
    {
        _logger.Info<PeopleController>(nameof(GetMovies), "Request PersonId={PersonId}", personId);
        var result = await _moviesService.GetMoviesAsync(new PersonMoviesRequest(personId), cancellationToken);
        _logger.Info<PeopleController>(nameof(GetMovies), "Result success={IsSuccess}", result.IsSuccess);
        return HandleResult(result);
    }

    [HttpGet("{personId:int}/images")]
    public async Task<IActionResult> GetImages([FromRoute] int personId, CancellationToken cancellationToken)
    {
        _logger.Info<PeopleController>(nameof(GetImages), "Request PersonId={PersonId}", personId);
        var result = await _imagesService.GetImagesAsync(new PersonImagesRequest(personId), cancellationToken);
        _logger.Info<PeopleController>(nameof(GetImages), "Result success={IsSuccess}", result.IsSuccess);
        return HandleResult(result);
    }
}
