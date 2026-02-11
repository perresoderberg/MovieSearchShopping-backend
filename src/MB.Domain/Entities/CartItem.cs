using MB.Domain.Common;
using MB.Domain.ValueObjects.User;
using MB.Domain.ValueObjects.Movie;

namespace MB.Domain.Entities;

public sealed class CartItem
{
    private CartItem(UserId userId, MovieId movieId, string movieTitle, decimal price, string currency, int quantity)
    {
        UserId = userId;
        MovieId = movieId;
        MovieTitle = movieTitle;
        Price = price;
        Currency = currency;
        Quantity = quantity;
        AddedAt = DateTime.UtcNow;
    }

    public UserId UserId { get; private set; }
    public MovieId MovieId { get; private set; }
    public string MovieTitle { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public string Currency { get; private set; } = "SEK";
    public int Quantity { get; private set; }
    public DateTime AddedAt { get; private set; }

    public static Result<CartItem> Create(UserId userId, MovieId movieId, string movieTitle, decimal price, string currency = "SEK", int quantity = 1)
    {
        if (string.IsNullOrWhiteSpace(movieTitle))
        {
            return Result<CartItem>.Fail(DomainErrors.InvalidValue("MovieTitle"));
        }

        if (price < 0)
        {
            return Result<CartItem>.Fail(DomainErrors.InvalidValue("Price"));
        }

        if (quantity < 1 || quantity > 99)
        {
            return Result<CartItem>.Fail(DomainErrors.InvalidValue("Quantity"));
        }

        var normalizedCurrency = string.IsNullOrWhiteSpace(currency) ? "SEK" : currency.Trim().ToUpperInvariant();
        if (normalizedCurrency.Length > 10)
        {
            return Result<CartItem>.Fail(DomainErrors.InvalidValue("Currency"));
        }

        return Result<CartItem>.Ok(new CartItem(userId, movieId, movieTitle, price, normalizedCurrency, quantity));
    }

    public void UpdateQuantity(int quantity)
    {
        if (quantity < 1 || quantity > 99)
        {
            throw new InvalidOperationException("Invalid quantity");
        }

        Quantity = quantity;
    }
}
