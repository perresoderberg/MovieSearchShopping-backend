using System.Security.Claims;
using Asp.Versioning;
using MB.Application.Interfaces.Services;
using MB.Domain.ValueObjects.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MB.Presentation.Controllers;

[ApiVersion("1.0")]
[Route("api/profile")]
[Authorize]
public sealed class ProfileController : ApiControllerBase
{
    private readonly IProfileService _profileService;
    private readonly ILogger<ProfileController> _logger;

    public ProfileController(IProfileService profileService, ILogger<ProfileController> logger)
    {
        _profileService = profileService;
        _logger = logger;
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUser(CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        if (userIdClaim is null || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized();
        }

        var userIdResult = UserId.Create(userId);
        if (userIdResult.IsFailure)
        {
            return Unauthorized();
        }

        var result = await _profileService.GetCurrentUserAsync(userIdResult.Value!, cancellationToken);

        if (result.IsFailure)
        {
            return result.Error.Message.Contains("not found", StringComparison.OrdinalIgnoreCase)
                ? NotFound(result.Error)
                : BadRequest(result.Error);
        }

        return Ok(result.Value);
    }
}
