using MB.Domain.Entities;
using MB.Domain.ValueObjects.Movie;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public sealed class MovieGenresConfiguration
    : IEntityTypeConfiguration<MovieGenres>
{
    public void Configure(EntityTypeBuilder<MovieGenres> entity)
    {
        entity.ToTable("MovieGenres");

        entity.HasKey(x => new { x.MovieId, x.GenreId });

        entity.Property(x => x.MovieId)
            .HasConversion(
                id => id.Value,
                value => MovieId.Create(value).Value!);

        entity.HasOne<Movie>()
            .WithMany(m => m.MovieGenres)
            .HasForeignKey(x => x.MovieId)
            .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(x => x.Genre)
            .WithMany(g => g.MovieGenres)
            .HasForeignKey(x => x.GenreId);
    }
}