using MB.Application.Interfaces.Persistence;
using MB.Domain.Entities;
using MB.Domain.ValueObjects;
using MB.Domain.ValueObjects.Movie;
using MB.Domain.ValueObjects.Person;
using MB.Domain.ValueObjects.Review;
using MB.Domain.ValueObjects.User;
using Microsoft.EntityFrameworkCore;

namespace MB.Infrastructure.Database;

public sealed class MovieDbContext : DbContext, IApplicationDbContext
{
    public MovieDbContext(DbContextOptions<MovieDbContext> options) : base(options)
    {
    }

    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Person> People => Set<Person>();
    public DbSet<MoviePerson> MoviePeople => Set<MoviePerson>();
    public DbSet<MovieReview> MovieReviews => Set<MovieReview>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<MovieGenreLink> MovieGenreLinks => Set<MovieGenreLink>();
    public DbSet<User> Users => Set<User>();
    public DbSet<UserExternalLogin> UserExternalLogins => Set<UserExternalLogin>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        modelBuilder.Entity<Movie>(entity =>
        {
            entity.ToTable("Movies");

            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id)
                .HasConversion(
                    id => id.Value,
                    value => MovieId.Create(value).Value!);

            entity.OwnsOne(m => m.Title, title =>
            {
                title.Property(t => t.Value).HasColumnName("Title").IsRequired();
            });

            entity.OwnsOne(m => m.Overview, overview =>
            {
                overview.Property(o => o.Value).HasColumnName("Overview");
            });

            entity.OwnsOne(m => m.Homepage, homepage =>
            {
                homepage.Property(h => h.Value).HasColumnName("Homepage").HasConversion(
                    uri => uri != null ? uri.ToString() : null!,
                    s => !string.IsNullOrEmpty(s) ? new Uri(s, UriKind.Absolute) : null!);
            });

            entity.OwnsOne(m => m.ReleaseDate, releaseDate =>
            {
                releaseDate.Property(rd => rd.Value)
                    .HasColumnName("ReleaseDate")
                    .HasConversion(
                        date => DateTime.SpecifyKind(date.ToDateTime(TimeOnly.MinValue), DateTimeKind.Utc),
                        dt => DateOnly.FromDateTime(dt));
            });

            entity.OwnsOne(m => m.Runtime, runtime =>
            {
                runtime.Property(r => r.Value).HasColumnName("Runtime");
            });

            entity.OwnsOne(m => m.Tagline, tagline =>
            {
                tagline.Property(t => t.Value).HasColumnName("Tagline");
            });

            entity.OwnsOne(m => m.VoteAverage, voteAverage =>
            {
                voteAverage.Property(va => va.Value).HasColumnName("VoteAverage");
            });

            entity.OwnsOne(m => m.VoteCount, voteCount =>
            {
                voteCount.Property(vc => vc.Value).HasColumnName("VoteCount");
            });

            entity.OwnsOne(m => m.Popularity, popularity =>
            {
                popularity.Property(p => p.Value).HasColumnName("Popularity");
            });

            entity.OwnsOne(m => m.OriginalLanguage, language =>
            {
                language.Property(l => l.Value).HasColumnName("OriginalLanguage").IsRequired();
            });

            entity.OwnsOne(m => m.Budget, budget =>
            {
                budget.Property(b => b.Value).HasColumnName("Budget");
            });

            entity.OwnsOne(m => m.PosterPath, posterPath =>
            {
                posterPath.Property(pp => pp.Value).HasColumnName("PosterPath");
            });

            entity.OwnsOne(m => m.Revenue, revenue =>
            {
                revenue.Property(r => r.Value).HasColumnName("Revenue");
            });

            entity.OwnsOne(m => m.ImdbId, imdbId =>
            {
                imdbId.Property(i => i.Value).HasColumnName("ImdbId").HasMaxLength(20);
            });

            entity.OwnsOne(m => m.OriginalCountry, originalCountry =>
            {
                originalCountry.Property(c => c.Value).HasColumnName("OriginalCountry").HasMaxLength(10);
            });
        });

        modelBuilder.Entity<Genre>(entity =>
        {
            entity.ToTable("Genres");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).ValueGeneratedOnAdd();
            entity.Property(x => x.MovieGenreId).IsRequired();
            entity.Property(x => x.Name).HasMaxLength(100).IsRequired();
            entity.HasIndex(x => x.MovieGenreId).IsUnique();

            entity.HasData(
                Genre.WithId(1, 28, "Action"),
                Genre.WithId(2, 12, "Adventure"),
                Genre.WithId(3, 16, "Animation"),
                Genre.WithId(4, 35, "Comedy"),
                Genre.WithId(5, 80, "Crime"),
                Genre.WithId(6, 99, "Documentary"),
                Genre.WithId(7, 18, "Drama"),
                Genre.WithId(8, 10751, "Family"),
                Genre.WithId(9, 14, "Fantasy"),
                Genre.WithId(10, 36, "History"),
                Genre.WithId(11, 27, "Horror"),
                Genre.WithId(12, 10402, "Music"),
                Genre.WithId(13, 9648, "Mystery"),
                Genre.WithId(14, 10749, "Romance"),
                Genre.WithId(15, 878, "Science Fiction"),
                Genre.WithId(16, 10770, "TV Movie"),
                Genre.WithId(17, 53, "Thriller"),
                Genre.WithId(18, 10752, "War"),
                Genre.WithId(19, 37, "Western"));
        });

        modelBuilder.Entity<MovieGenreLink>(entity =>
        {
            entity.ToTable("MovieGenres");
            entity.HasKey(x => new { x.MovieId, x.GenreId });

            entity.Property(x => x.MovieId)
                .HasConversion(
                    id => id.Value,
                    value => MovieId.Create(value).Value!);

            entity.HasOne<Movie>()
                .WithMany()
                .HasForeignKey(x => x.MovieId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne<Genre>()
                .WithMany()
                .HasForeignKey(x => x.GenreId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Person>(entity =>
        {
            entity.ToTable("People");

            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id)
                .HasConversion(
                    id => id.Value,
                    value => PersonId.Create(value).Value!);

            entity.OwnsOne(p => p.Name, name =>
            {
                name.Property(n => n.Value).HasColumnName("Name").IsRequired();
            });

            entity.Property(x => x.Gender)
                .HasConversion<int>();

            entity.OwnsOne(p => p.Popularity, popularity =>
            {
                popularity.Property(p => p.Value).HasColumnName("Popularity");
            });

            entity.OwnsOne(p => p.ProfilePath, profilePath =>
            {
                profilePath.Property(pp => pp.Value).HasColumnName("ProfilePath");
            });
        });

        modelBuilder.Entity<MoviePerson>(entity =>
        {
            entity.ToTable("MoviePeople");
            entity.HasKey(x => new { x.MovieId, x.PersonId, x.CreditId });

            entity.Property(x => x.MovieId)
                .HasConversion(
                    id => id.Value,
                    value => MovieId.Create(value).Value!);

            entity.Property(x => x.PersonId)
                .HasConversion(
                    id => id.Value,
                    value => PersonId.Create(value).Value!);

            entity.OwnsOne(mp => mp.Character, character =>
            {
                character.Property(c => c.Value).HasColumnName("Character");
            });

            entity.Property(x => x.CreditId)
                .HasConversion(
                    credit => credit.Value,
                    value => CreditId.Create(value).Value!);
        });

        modelBuilder.Entity<MovieReview>(entity =>
        {
            entity.ToTable("MovieReviews");

            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id)
                .HasConversion(
                    id => id.Value,
                    value => ReviewId.Create(value).Value!);

            entity.Property(x => x.MovieId)
                .HasConversion(
                    id => id.Value,
                    value => MovieId.Create(value).Value!);

            entity.OwnsOne(mr => mr.Author, author =>
            {
                author.Property(a => a.Value).HasColumnName("Author").IsRequired();
            });

            entity.OwnsOne(mr => mr.Rating, rating =>
            {
                rating.Property(r => r.Value).HasColumnName("Rating");
            });

            entity.OwnsOne(mr => mr.Content, content =>
            {
                content.Property(c => c.Value).HasColumnName("Content").IsRequired();
            });
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");

            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id)
                .HasConversion(
                    id => id.Value,
                    value => UserId.Create(value).Value!);

            entity.OwnsOne(u => u.Email, email =>
            {
                email.Property(e => e.Value).HasColumnName("Email").IsRequired();
                email.HasIndex(e => e.Value).IsUnique();
            });

            entity.OwnsOne(u => u.Name, name =>
            {
                name.Property(n => n.Value).HasColumnName("Name").IsRequired();
            });

            entity.OwnsOne(u => u.PasswordHash, passwordHash =>
            {
                passwordHash.Property(ph => ph.Value).HasColumnName("PasswordHash");
            });

            entity.Property(u => u.Gender)
                .HasConversion<int>();

            entity.Property(u => u.Phone)
                .HasMaxLength(50);

            entity.Property(u => u.HomeAddress)
                .HasMaxLength(500);

            entity.HasMany(u => u.ExternalLogins)
                .WithOne(x => x.User)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.Navigation(u => u.ExternalLogins).HasField("_externalLogins");
        });

        modelBuilder.Entity<UserExternalLogin>(entity =>
        {
            entity.ToTable("UserExternalLogins");

            entity.HasKey(x => new { x.UserId, x.Provider, x.ExternalId });

            entity.Property(x => x.UserId)
                .HasConversion(
                    id => id.Value,
                    value => UserId.Create(value).Value!);

            entity.Property(x => x.Provider)
                .HasConversion<int>();

            entity.Property(x => x.ExternalId)
                .HasMaxLength(256);

            entity.HasIndex(x => new { x.Provider, x.ExternalId })
                .IsUnique();
        });

        modelBuilder.Entity<CartItem>(entity =>
        {
            entity.ToTable("CartItems");

            entity.HasKey(x => new { x.UserId, x.MovieId });

            entity.Property(x => x.UserId)
                .HasConversion(
                    id => id.Value,
                    value => UserId.Create(value).Value!);

            entity.Property(x => x.MovieId)
                .HasConversion(
                    id => id.Value,
                    value => MovieId.Create(value).Value!);

            entity.Property(x => x.Price)
                .HasPrecision(18, 2)
                .IsRequired();

            entity.Property(x => x.Currency)
                .HasMaxLength(10)
                .IsRequired();

            entity.Property(x => x.Quantity)
                .IsRequired();
        });

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.ToTable("RefreshTokens");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.UserId)
                .HasConversion(
                    id => id.Value,
                    value => UserId.Create(value).Value!);

            entity.Property(x => x.TokenHash)
                .HasMaxLength(256)
                .IsRequired();

            entity.Property(x => x.UserAgent)
                .HasMaxLength(512);

            entity.Property(x => x.IpAddress)
                .HasMaxLength(64);

            entity.HasIndex(x => x.UserId);
            entity.HasIndex(x => x.TokenHash);
        });
    }
}
