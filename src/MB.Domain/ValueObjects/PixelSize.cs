using MB.Domain.Common;

namespace MB.Domain.ValueObjects;

public sealed record PixelSizeHeight : ValueObject
{
    private PixelSizeHeight(int value) => Value = value;

    public int Value { get; }

    public static Result<PixelSizeHeight> Create(int value) =>
        value <= 0 ? Result<PixelSizeHeight>.Fail(DomainErrors.OutOfRange(nameof(PixelSizeHeight))) : Result<PixelSizeHeight>.Ok(new PixelSizeHeight(value));
}

public sealed record PixelSizeWidth : ValueObject
{
    private PixelSizeWidth(int value) => Value = value;

    public int Value { get; }

    public static Result<PixelSizeWidth> Create(int value) =>
        value <= 0 ? Result<PixelSizeWidth>.Fail(DomainErrors.OutOfRange(nameof(PixelSizeWidth))) : Result<PixelSizeWidth>.Ok(new PixelSizeWidth(value));
}
