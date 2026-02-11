using Microsoft.AspNetCore.Mvc;

namespace MB.Presentation.Middleware;

public sealed class ApiVersionQueryStringMiddleware
{
    private const string ApiVersionQueryParamName = "api-version";

    private readonly RequestDelegate _next;

    public ApiVersionQueryStringMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value ?? string.Empty;

        if (path.StartsWith("/api", StringComparison.OrdinalIgnoreCase) &&
            !context.Request.Query.ContainsKey(ApiVersionQueryParamName))
        {
            var problem = new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Missing api-version",
                Detail = $"Query string parameter '{ApiVersionQueryParamName}' is required."
            };

            context.Response.StatusCode = problem.Status.Value;
            await context.Response.WriteAsJsonAsync(problem);
            return;
        }

        await _next(context);
    }
}

