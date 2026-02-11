using FluentAssertions;
using MB.Domain.Common;
using MB.Domain.ValueObjects.Movie;

namespace MB.Domain.Tests.ValueObjects;

/// <summary>
/// Example domain tests - testing value object creation and validation.
/// No mocking needed, just test the Result pattern.
/// </summary>
public class MovieIdTests
{
    [Fact]
    public void Create_ValidId_ShouldReturnSuccess()
    {
        // Arrange
        var validId = 597;

        // Act
        var result = MovieId.Create(validId);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Value.Should().Be(validId);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public void Create_InvalidId_ShouldReturnFailure(int invalidId)
    {
        // Act
        var result = MovieId.Create(invalidId);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be(ErrorCodes.OutOfRange);
    }

    [Fact]
    public void Create_LargeValidId_ShouldReturnSuccess()
    {
        // Arrange
        var largeId = 999999;

        // Act
        var result = MovieId.Create(largeId);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.Value.Should().Be(largeId);
    }
}
