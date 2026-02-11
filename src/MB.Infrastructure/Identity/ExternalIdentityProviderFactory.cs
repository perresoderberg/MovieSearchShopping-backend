using MB.Application.Interfaces.Identity;
using MB.Domain.Enums;

namespace MB.Infrastructure.Identity;

public sealed class ExternalIdentityProviderFactory : IExternalIdentityProviderFactory
{
    private readonly IReadOnlyDictionary<AuthProvider, IExternalIdentityProvider> _providers;

    public ExternalIdentityProviderFactory(IEnumerable<IExternalIdentityProvider> providers)
    {
        _providers = providers.ToDictionary(p => p.Provider);
    }

    public IExternalIdentityProvider GetProvider(AuthProvider provider)
    {
        if (_providers.TryGetValue(provider, out var p))
            return p;
        throw new NotSupportedException($"External provider {provider} is not registered.");
    }
}
