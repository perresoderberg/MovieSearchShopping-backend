using Asp.Versioning;
using MB.Application.Features.People.Requests;
using MB.Application.Interfaces.Services;
using MB.Application.Logging;
using Microsoft.AspNetCore.Mvc;

namespace MB.Presentation.Controllers;

[ApiVersion("1.0")]
[Route("api/people")]
public sealed class PeopleController : ApiControllerBase
{
    private readonly IPersonApplicationService _personApplicationService;
    private readonly IPersonQueryService _personQueryService;
    private readonly IPersonCommandService _personCommandService;
    private readonly ILogger<PeopleController> _logger;

    public PeopleController(IPersonQueryService personQueryService, ILogger<PeopleController> logger, IPersonCommandService personCommandService, IPersonApplicationService personApplicationService)
    {
        _personQueryService = personQueryService;
        _logger = logger;
        _personCommandService = personCommandService;
        _personApplicationService = personApplicationService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAllPeopleRequest request, CancellationToken ct)
    {
        _logger.Info<PeopleController>(nameof(GetAll), "Request {@Request}", request);
        var result = await _personQueryService.GetAllAsync(request, ct);
        _logger.Info<PeopleController>(nameof(GetAll), "Result success={IsSuccess}", result.IsSuccess);
        return HandleResult(result);
    }

    [HttpGet("{personId:int}/movies")]
    public async Task<IActionResult> GetMovies([FromRoute] int personId, CancellationToken ct)
    {
        _logger.Info<PeopleController>(nameof(GetMovies), "Request PersonId={PersonId}", personId);
        var result = await _personQueryService.GetMoviesAsync(new PersonMoviesRequest(personId), ct);
        _logger.Info<PeopleController>(nameof(GetMovies), "Result success={IsSuccess}", result.IsSuccess);
        return HandleResult(result);
    }

    [HttpGet("{personId:int}/details")]
    public async Task<IActionResult> GetDetails([FromRoute] int personId, CancellationToken ct)
    {
        _logger.Info<PeopleController>(nameof(GetDetails), "Request PersonId={PersonId}", personId);
        var request = new PersonDetailsRequest(personId);
        var result = await _personApplicationService.GetDetailsAsync(request, ct);
        _logger.Info<PeopleController>(nameof(GetDetails), "Result success={IsSuccess}", result.IsSuccess);
        return HandleResult(result);
    }

    [HttpGet("{personId:int}/images")]
    public async Task<IActionResult> GetImages([FromRoute] int personId, CancellationToken ct)
    {
        _logger.Info<PeopleController>(nameof(GetImages), "Request PersonId={PersonId}", personId);
        var request = new PersonImagesRequest(personId);
        var result = await _personApplicationService.GetImagesAsync(request, ct);
        _logger.Info<PeopleController>(nameof(GetImages), "Result success={IsSuccess}", result.IsSuccess);
        return HandleResult(result);
    }
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeletePerson(
    int id,
    CancellationToken ct)
    {
        var result = await _personCommandService.DeleteAsync(id, ct);

        if (result.IsFailure)
            return Problem(result.Error.Message);

        return NoContent();
    }
}