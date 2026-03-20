using MB.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public sealed class PersonImageConfiguration
    : IEntityTypeConfiguration<PersonImage>
{
    public void Configure(EntityTypeBuilder<PersonImage> entity)
    {
        entity.ToTable("PersonImages");

        entity.HasKey(x => new { x.PersonId, x.Path });

        entity.Property(x => x.Path)
            .HasMaxLength(500)
            .IsRequired();

        entity.HasOne<Person>()
            .WithMany()
            .HasForeignKey(x => x.PersonId)
            .OnDelete(DeleteBehavior.Cascade);

        entity.OwnsOne(x => x.Size, s =>
        {
            s.Property(x => x.Width)
                .HasColumnName("Width");

            s.Property(x => x.Height)
                .HasColumnName("Height");
        });
    }
}