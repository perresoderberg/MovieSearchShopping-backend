using MB.Application.Interfaces.External;
using MB.Infrastructure.Database;
using MB.Presentation.IntegrationTests.Fakes;
using MB.Presentation.IntegrationTests.Fixtures;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace MB.Presentation.IntegrationTests;

/// <summary>
/// Custom WebApplicationFactory that replaces the real database and external client
/// with test versions for integration testing.
/// </summary>
public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly SqliteDbCollectionFixture _dbFixture;

    public CustomWebApplicationFactory(SqliteDbCollectionFixture dbFixture)
    {
        _dbFixture = dbFixture;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Remove the real DbContext registration
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));
            if (descriptor != null)
            {
                services.Remove(descriptor);
            }

            // Add the test DbContext using the shared SQLite fixture
            services.AddSingleton(_dbFixture.DbContextOptions);
            services.AddScoped<ApplicationDbContext>(provider =>
            {
                var options = provider.GetRequiredService<DbContextOptions<ApplicationDbContext>>();
                return new ApplicationDbContext(options);
            });

            // Remove the real IMovieExternalClient registration
            var clientDescriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(IExternalClient));
            if (clientDescriptor != null)
            {
                services.Remove(clientDescriptor);
            }

            // Add the fake IMovieExternalClient
            services.AddScoped<IExternalClient, FakeMovieExternalClient>();

            // Suppress Serilog file logging in tests (optional)
            services.AddLogging(loggingBuilder =>
            {
                loggingBuilder.ClearProviders();
                loggingBuilder.AddDebug();
            });
        });

        // Use test environment
        builder.UseEnvironment("Testing");
    }
}
