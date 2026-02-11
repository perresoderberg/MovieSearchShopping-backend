using System.Text.Json.Serialization;

namespace MB.Application.Features.Auth.External;

public sealed record ExternalLoginResponse(
    string UserId,
    string Email,
    string Name,
    [property: JsonIgnore] string AccessToken,
    [property: JsonIgnore] string RefreshTokenPlain,
    [property: JsonIgnore] DateTime RefreshExpiresAt);
