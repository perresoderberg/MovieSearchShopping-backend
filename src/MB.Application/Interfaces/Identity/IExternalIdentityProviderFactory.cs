using MB.Domain.Enums;

namespace MB.Application.Interfaces.Identity;

public interface IExternalIdentityProviderFactory
{
    IExternalIdentityProvider GetProvider(AuthProvider provider);
}
