using MB.Domain.Entities;
using MB.Domain.ValueObjects.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public sealed class RefreshTokenConfiguration
    : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> entity)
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
    }
}