using MB.Domain.Entities;
using MB.Domain.ValueObjects.Movie;
using MB.Domain.ValueObjects.Review;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public sealed class MovieReviewConfiguration
    : IEntityTypeConfiguration<MovieReview>
{
    public void Configure(EntityTypeBuilder<MovieReview> entity)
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

        entity.HasIndex(x => x.MovieId);

        entity.OwnsOne(x => x.Author, a =>
        {
            a.Property(x => x.Value)
                .HasColumnName("Author")
                .HasMaxLength(400)
                .IsRequired();
        });

        entity.OwnsOne(x => x.Rating, r =>
        {
            r.Property(x => x.Value)
                .HasColumnName("Rating")
                .HasPrecision(3, 1);
        });

        entity.OwnsOne(x => x.Content, c =>
        {
            c.Property(x => x.Value)
                .HasColumnName("Content")
                .IsRequired();
        });
    }
}