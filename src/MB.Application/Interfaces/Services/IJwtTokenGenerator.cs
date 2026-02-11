using MB.Domain.Entities;

namespace MB.Application.Interfaces.Services;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}
