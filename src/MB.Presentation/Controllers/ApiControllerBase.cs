using MB.Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace MB.Presentation.Controllers;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    protected IActionResult HandleResult<T>(Result<T> result)
    {
        if (result.IsSuccess)
            return Ok(result.Value);

        if (result.Error.Code == ErrorCodes.NotFound)
            return NotFound();
        if (result.Error.Code == ErrorCodes.Unauthorized)
            return Unauthorized();

        if (result.Error.Code == ErrorCodes.ExternalServiceFailure)
            return Problem(
                detail: result.Error.Message,
                title: result.Error.Code,
                statusCode: StatusCodes.Status503ServiceUnavailable);

        return Problem(
            detail: result.Error.Message,
            title: result.Error.Code,
            statusCode: StatusCodes.Status400BadRequest);
    }
}
