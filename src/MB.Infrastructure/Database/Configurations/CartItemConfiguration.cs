using MB.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MB.Infrastructure.Database.Configurations;

public sealed class CartItemConfiguration
    : IEntityTypeConfiguration<CartItem>
{
    public void Configure(EntityTypeBuilder<CartItem> entity)
    {
        entity.ToTable("CartItems");

        entity.HasKey(x => new { x.UserId, x.MovieId });

        entity.Property(x => x.MovieTitle)
            .IsRequired();

        entity.Property(x => x.Price)
            .HasPrecision(18, 2)
            .IsRequired();

        entity.Property(x => x.Currency)
            .HasMaxLength(3)
            .IsRequired();

        entity.Property(x => x.Quantity)
            .IsRequired();
    }
}
