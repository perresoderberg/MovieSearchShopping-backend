using Asp.Versioning;
using MB.Application.Interfaces.Services;
using MB.Application.Logging;
using Microsoft.AspNetCore.Mvc;

namespace MB.Presentation.Controllers;

[ApiVersion("1.0")]
[Route("api/genres")]
public sealed class GenresController : ApiControllerBase
{
    private readonly IGenresListService _listService;
    private readonly ILogger<GenresController> _logger;

    public GenresController(IGenresListService listService, ILogger<GenresController> logger)
    {
        _listService = listService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        _logger.Info<GenresController>(nameof(GetAll), "Request");
        var result = await _listService.GetAllAsync(cancellationToken);
        _logger.Info<GenresController>(nameof(GetAll), "Result success={IsSuccess}", result.IsSuccess);
        return HandleResult(result);
    }
}
