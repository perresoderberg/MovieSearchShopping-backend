using MB.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public sealed class GenreConfiguration
    : IEntityTypeConfiguration<Genre>
{
    public void Configure(EntityTypeBuilder<Genre> entity)
    {
        entity.ToTable("Genres");

        entity.HasKey(x => x.Id);

        entity.Property(x => x.Id)
            .ValueGeneratedOnAdd();

        entity.Property(x => x.MovieGenreId)
            .IsRequired();

        entity.Property(x => x.Name)
            .HasMaxLength(100)
            .IsRequired();

        entity.HasIndex(x => x.MovieGenreId)
            .IsUnique();

        entity.HasMany(x => x.MovieGenres)
            .WithOne(x => x.Genre)
            .HasForeignKey(x => x.GenreId);

        entity.Navigation(x => x.MovieGenres)
            .HasField("_movieGenres");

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
            Genre.WithId(19, 37, "Western")
        );
    }
}