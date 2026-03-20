using MB.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public sealed class UserConfiguration
    : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> entity)
    {
        entity.ToTable("Users");

        entity.HasKey(x => x.Id);

        entity.Property(x => x.Gender)
            .HasConversion<int>();

        entity.OwnsOne(x => x.Email, e =>
        {
            e.Property(x => x.Value)
                .HasColumnName("Email")
                .IsRequired();

            e.HasIndex(x => x.Value)
                .IsUnique();
        });

        entity.OwnsOne(x => x.Name, n =>
        {
            n.Property(x => x.Value)
                .HasColumnName("Name")
                .HasMaxLength(200)
                .IsRequired();
        });

        entity.OwnsOne(x => x.PasswordHash, p =>
        {
            p.Property(x => x.Value)
                .HasColumnName("PasswordHash");
        });

        entity.Property(x => x.Phone)
            .HasMaxLength(50);

        entity.Property(x => x.HomeAddress)
            .HasMaxLength(500);

        entity.HasMany(u => u.ExternalLogins)
            .WithOne(x => x.User)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}