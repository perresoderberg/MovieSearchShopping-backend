using MB.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace MB.Application.Interfaces.Persistence;

public interface IApplicationDbContext
{
    DbSet<Movie> Movies { get; }
    DbSet<Person> People { get; }
    DbSet<MoviePerson> MoviePeople { get; }
    DbSet<MovieReview> MovieReviews { get; }
    DbSet<Genre> Genres { get; }
    DbSet<MovieGenres> MovieGenres { get; }
    DbSet<User> Users { get; }
    DbSet<UserExternalLogin> UserExternalLogins { get; }
    DbSet<CartItem> CartItems { get; }
    DbSet<RefreshToken> RefreshTokens { get; }
    EntityEntry<TEntity> Entry<TEntity>(TEntity entity) where TEntity : class;
    DatabaseFacade Database { get; }
    Task<int> SaveChangesAsync(CancellationToken ct);
}
