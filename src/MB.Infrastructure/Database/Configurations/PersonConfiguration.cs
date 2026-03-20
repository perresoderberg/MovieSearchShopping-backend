using MB.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public sealed class PersonConfiguration
    : IEntityTypeConfiguration<Person>
{
    public void Configure(EntityTypeBuilder<Person> entity)
    {
        entity.ToTable("People");

        entity.HasKey(x => x.Id);

        entity.Property(x => x.Gender)
            .HasConversion<int>();

        entity.OwnsOne(x => x.Name, n =>
        {
            n.Property(x => x.Value)
                .HasColumnName("Name")
                .IsRequired();
        });

        entity.OwnsOne(x => x.Popularity, p =>
        {
            p.Property(x => x.Value)
                .HasColumnName("Popularity");
        });

        entity.OwnsOne(x => x.ProfilePath, p =>
        {
            p.Property(x => x.Value)
                .HasColumnName("ProfilePath");
        });

        entity.OwnsOne(x => x.Biography, b =>
        {
            b.Property(x => x.Value)
                .HasColumnName("Biography");
        });

        entity.OwnsOne(x => x.Birthday, b =>
        {
            b.Property(x => x.Value)
                .HasColumnName("Birthday")
                .HasConversion(
                    d => DateTime.SpecifyKind(d.ToDateTime(TimeOnly.MinValue), DateTimeKind.Utc),
                    d => DateOnly.FromDateTime(d));
        });

        entity.OwnsOne(x => x.Deathday, d =>
        {
            d.Property(x => x.Value)
                .HasColumnName("Deathday")
                .HasConversion(
                    x => DateTime.SpecifyKind(x.ToDateTime(TimeOnly.MinValue), DateTimeKind.Utc),
                    x => DateOnly.FromDateTime(x));
        });

        entity.OwnsOne(x => x.ImdbId, i =>
        {
            i.Property(x => x.Value)
                .HasColumnName("ImdbId")
                .HasMaxLength(20);
        });

        entity.OwnsOne(x => x.PlaceOfBirth, p =>
        {
            p.Property(x => x.Value)
                .HasColumnName("PlaceOfBirth")
                .HasMaxLength(200);
        });

        entity.Property(x => x.RowVersion)
            .IsRowVersion()
            .IsConcurrencyToken();
    }
}