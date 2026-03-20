using MB.Infrastructure.Database;
using MB.Presentation.IntegrationTests.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace MB.Presentation.IntegrationTests.Fixtures;

/// <summary>
/// Shared SQLite in-memory database fixture for the entire test collection.
/// Keeps a single connection open for the lifetime of the collection.
/// </summary>
public class SqliteDbCollectionFixture : IDisposable
{
    private readonly SqliteConnection _connection;

    public DbContextOptions<ApplicationDbContext> DbContextOptions { get; }

    public SqliteDbCollectionFixture()
    {
        // Create and open a single in-memory SQLite connection
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        // Build DbContextOptions using the open connection
        DbContextOptions = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(_connection)
            .Options;

        // Create the schema and seed initial data
        using var context = new ApplicationDbContext(DbContextOptions);
        context.Database.EnsureCreated();
        SeedData.Seed(context);
    }

    /// <summary>
    /// Resets and reseeds the database. Call this before each test to ensure isolation.
    /// </summary>
    public void ResetAndSeed()
    {
        using var context = new ApplicationDbContext(DbContextOptions);
        SeedData.ResetAndSeed(context);
    }

    public void Dispose()
    {
        _connection?.Dispose();
    }
}

/// <summary>
/// xUnit collection definition for sharing the SQLite fixture across all tests.
/// </summary>
[CollectionDefinition(nameof(SqliteDbCollection))]
public class SqliteDbCollection : ICollectionFixture<SqliteDbCollectionFixture>
{
    // This class has no code, and is never created. Its purpose is simply
    // to be the place to apply [CollectionDefinition] and all the
    // ICollectionFixture<> interfaces.
}
