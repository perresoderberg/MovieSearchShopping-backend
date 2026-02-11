using MB.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MB.Application.Interfaces.Persistence;

public interface IApplicationDbContext
{
    DbSet<Movie> Movies { get; }
    DbSet<Person> People { get; }
    DbSet<MoviePerson> MoviePeople { get; }
    DbSet<MovieReview> MovieReviews { get; }
    DbSet<Genre> Genres { get; }
    DbSet<MovieGenreLink> MovieGenreLinks { get; }
    DbSet<User> Users { get; }
    DbSet<UserExternalLogin> UserExternalLogins { get; }
    DbSet<CartItem> CartItems { get; }
    DbSet<RefreshToken> RefreshTokens { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
