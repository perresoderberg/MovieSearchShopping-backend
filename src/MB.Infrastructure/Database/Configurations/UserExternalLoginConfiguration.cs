using MB.Domain.Entities;
using MB.Domain.ValueObjects.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public sealed class UserExternalLoginConfiguration
    : IEntityTypeConfiguration<UserExternalLogin>
{
    public void Configure(EntityTypeBuilder<UserExternalLogin> entity)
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
    }
}