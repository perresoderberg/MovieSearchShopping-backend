using System.Text.Json.Serialization;

namespace MB.Application.Features.Auth.Register;

public sealed record RegisterResponse(
    string UserId,
    string Email,
    string Name,
    [property: JsonIgnore] string AccessToken,
    [property: JsonIgnore] string RefreshTokenPlain,
    [property: JsonIgnore] DateTime RefreshExpiresAt);
