using MB.Application.Interfaces.Persistence;
using MB.Domain.Common;
using MB.Domain.Entities;
using MB.Domain.ValueObjects.Movie;
using MB.Domain.ValueObjects.MoviePerson;
using MB.Domain.ValueObjects.Person;
using MB.Domain.ValueObjects.Review;
using MB.Domain.ValueObjects.User;
using MB.Infrastructure.Database.Converters;
using Microsoft.EntityFrameworkCore;

namespace MB.Infrastructure.Database;
public sealed class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Person> People => Set<Person>();
    public DbSet<MoviePerson> MoviePeople => Set<MoviePerson>();
    public DbSet<MovieReview> MovieReviews => Set<MovieReview>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<MovieGenres> MovieGenres => Set<MovieGenres>();
    public DbSet<PersonImage> PersonImages => Set<PersonImage>();
    public DbSet<User> Users => Set<User>();
    public DbSet<UserExternalLogin> UserExternalLogins => Set<UserExternalLogin>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void ConfigureConventions(ModelConfigurationBuilder builder)
    {
        builder.Properties<MovieId>()
            .HaveConversion<MovieIdConverter>();

        builder.Properties<PersonId>()
            .HaveConversion<PersonIdConverter>();

        builder.Properties<UserId>()
            .HaveConversion<UserIdConverter>();

        builder.Properties<ReviewId>()
            .HaveConversion<ReviewIdConverter>();

        builder.Properties<CreditId>()
            .HaveConversion<CreditIdConverter>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Ignore<ValueObject>();

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ApplicationDbContext).Assembly);
    }
}