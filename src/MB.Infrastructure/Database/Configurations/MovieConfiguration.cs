using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MB.Domain.Entities;

namespace MB.Infrastructure.Database.Configurations;

public sealed class MovieConfiguration
    : IEntityTypeConfiguration<Movie>
{
    public void Configure(EntityTypeBuilder<Movie> entity)
    {
        entity.ToTable("Movies");

        entity.HasKey(x => x.Id);

        entity.HasMany(m => m.MovieGenres)
            .WithOne()
            .HasForeignKey(x => x.MovieId)
            .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(m => m.MoviePeople)
            .WithOne()
            .HasForeignKey(x => x.MovieId)
            .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(m => m.Reviews)
            .WithOne()
            .HasForeignKey(x => x.MovieId)
            .OnDelete(DeleteBehavior.Cascade);

        entity.OwnsOne(x => x.Title, t =>
        {
            t.Property(x => x.Value)
                .HasColumnName("Title")
                .HasMaxLength(400)
                .IsRequired();
        });

        entity.OwnsOne(x => x.Overview, o =>
        {
            o.Property(x => x.Value)
                .HasColumnName("Overview")
                .HasColumnType("nvarchar(max)");
        });

        entity.OwnsOne(x => x.Homepage, h =>
        {
            h.Property(x => x.Value)
                .HasColumnName("Homepage")
                .HasConversion(
                    uri => uri.ToString(),
                    value => new Uri(value));
        });

        entity.OwnsOne(x => x.ReleaseDate, r =>
        {
            r.Property(x => x.Value)
                .HasColumnName("ReleaseDate")
                .HasConversion(
                    d => DateTime.SpecifyKind(d.ToDateTime(TimeOnly.MinValue), DateTimeKind.Utc),
                    d => DateOnly.FromDateTime(d));
        });

        entity.OwnsOne(x => x.Runtime, r =>
        {
            r.Property(x => x.Value)
                .HasColumnName("Runtime");
        });

        entity.OwnsOne(x => x.Tagline, t =>
        {
            t.Property(x => x.Value)
                .HasColumnName("Tagline");
        });

        entity.OwnsOne(x => x.VoteAverage, v =>
        {
            v.Property(x => x.Value)
                .HasColumnName("VoteAverage")
                .HasPrecision(3, 1);
        });

        entity.OwnsOne(x => x.VoteCount, v =>
        {
            v.Property(x => x.Value)
                .HasColumnName("VoteCount");
        });

        entity.OwnsOne(x => x.Popularity, p =>
        {
            p.Property(x => x.Value)
                .HasColumnName("Popularity");
        });

        entity.OwnsOne(x => x.OriginalLanguage, l =>
        {
            l.Property(x => x.Value)
                .HasColumnName("OriginalLanguage")
                .HasMaxLength(10)
                .IsRequired();
        });

        entity.OwnsOne(x => x.Budget, b =>
        {
            b.Property(x => x.Value)
                .HasColumnName("Budget");
        });

        entity.OwnsOne(x => x.Revenue, r =>
        {
            r.Property(x => x.Value)
                .HasColumnName("Revenue");
        });

        entity.OwnsOne(x => x.PosterPath, p =>
        {
            p.Property(x => x.Value)
                .HasColumnName("PosterPath");
        });

        entity.OwnsOne(x => x.ImdbId, i =>
        {
            i.Property(x => x.Value)
                .HasColumnName("ImdbId")
                .HasMaxLength(20);
        });

        entity.OwnsOne(x => x.OriginalCountry, c =>
        {
            c.Property(x => x.Value)
                .HasColumnName("OriginalCountry")
                .HasMaxLength(10);
        });

        entity.Property(x => x.LastModifiedUtc)
            .HasColumnName("LastModifiedUtc");

        entity.Property(x => x.RowVersion)
            .IsRowVersion()
            .IsConcurrencyToken();
    }
}