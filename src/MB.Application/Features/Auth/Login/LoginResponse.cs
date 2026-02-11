using System.Text.Json.Serialization;

namespace MB.Application.Features.Auth.Login;

public sealed record LoginResponse(
    string UserId,
    string Email,
    string Name,
    [property: JsonIgnore] string AccessToken,
    [property: JsonIgnore] string RefreshTokenPlain,
    [property: JsonIgnore] DateTime RefreshExpiresAt);
