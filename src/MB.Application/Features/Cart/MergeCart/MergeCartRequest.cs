namespace MB.Application.Features.Cart.MergeCart;

/// <summary>Guest cart payload sent on login to merge with authenticated cart.</summary>
public sealed record MergeCartRequest(IReadOnlyList<MergeCartItemRequest> Items);

public sealed record MergeCartItemRequest(
    int MovieId,
    string MovieTitle,
    decimal Price,
    string Currency = "SEK",
    int Quantity = 1
);
