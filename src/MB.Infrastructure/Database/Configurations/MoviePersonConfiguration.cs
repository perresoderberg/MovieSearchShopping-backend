using MB.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public sealed class MoviePersonConfiguration
    : IEntityTypeConfiguration<MoviePerson>
{
    public void Configure(EntityTypeBuilder<MoviePerson> entity)
    {
        entity.ToTable("MoviePeople");

        entity.HasKey(x => new { x.MovieId, x.PersonId, x.CreditId });

        entity.Property(x => x.Department)
            .HasConversion<int?>();

        entity.HasOne<Movie>()
            .WithMany(m => m.MoviePeople)
            .HasForeignKey(x => x.MovieId)
            .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(x => x.Person)
            .WithMany()
            .HasForeignKey(x => x.PersonId)
            .OnDelete(DeleteBehavior.Cascade);

        entity.OwnsOne(x => x.Character, c =>
        {
            c.Property(x => x.Value)
                .HasColumnName("Character");
        });
    }
}