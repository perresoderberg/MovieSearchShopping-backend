using MB.Application.Interfaces.Caching;
using MB.Application.Interfaces.External;
using MB.Application.Interfaces.Identity;
using MB.Application.Interfaces.Persistence;
using MB.Application.Interfaces.Services;
using MB.Infrastructure.Authentication;
using MB.Infrastructure.Caching;
using MB.Infrastructure.Database;
using MB.Infrastructure.External.Tmdb;
using MB.Infrastructure.Identity;
using MB.Infrastructure.Options;
using MB.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Polly;
using Polly.Extensions.Http;

namespace MB.Infrastructure;

public static class InfrastructureDI
{
    const int DB_TIME_OUT = 4;
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<DatabaseOptions>(configuration.GetSection(DatabaseOptions.SectionName));
        services.Configure<TmdbOptions>(configuration.GetSection(TmdbOptions.SectionName));
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));

        services.AddDbContext<ApplicationDbContext>((sp, options) =>
        {
            var configuration = sp.GetRequiredService<IConfiguration>();

            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Database connection string missing");

            options.UseSqlServer(connectionString, sql =>
            {
                sql.EnableRetryOnFailure(
                    maxRetryCount: 5,
                    maxRetryDelay: TimeSpan.FromSeconds(DB_TIME_OUT),
                    errorNumbersToAdd: null);
            });
        });

        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<ApplicationDbContext>());
        services.AddMemoryCache();
        services.AddScoped<ICacheService, MemoryCacheService>();

        services.AddHttpClient<IExternalClient, TmdbClient>()
            .AddPolicyHandler(GetRetryPolicy())
            .AddPolicyHandler(GetCircuitBreakerPolicy());

        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddScoped<IRefreshTokenService, RefreshTokenService>();
        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();

        services.AddSingleton<IExternalIdentityProvider, GoogleIdentityProvider>();
        services.AddSingleton<IExternalIdentityProvider, MicrosoftIdentityProvider>();
        services.AddSingleton<IExternalIdentityProvider, BankIdIdentityProvider>();
        services.AddSingleton<IExternalIdentityProviderFactory, ExternalIdentityProviderFactory>();

        services.AddScoped<IMovieReadRepository, MovieReadRepository>();
        services.AddScoped<IMovieWriteRepository, MovieWriteRepository>();
        services.AddScoped<IPersonReadRepository, PersonReadRepository>();
        services.AddScoped<IPersonWriteRepository, PersonWriteRepository>();

        services.AddScoped<IMovieReviewRepository, MovieReviewRepository>();
        services.AddScoped<IPersonImageRepository, PersonImageRepository>();
        return services;
    }

    private static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy() =>
        HttpPolicyExtensions
            .HandleTransientHttpError()
            .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));

    private static IAsyncPolicy<HttpResponseMessage> GetCircuitBreakerPolicy() =>
        HttpPolicyExtensions
            .HandleTransientHttpError()
            .CircuitBreakerAsync(4, TimeSpan.FromSeconds(DB_TIME_OUT));
}
