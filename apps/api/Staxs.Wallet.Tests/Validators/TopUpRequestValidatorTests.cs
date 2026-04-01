using FluentAssertions;
using Staxs.Wallet.Application.DTOs.Admin;
using Staxs.Wallet.Application.Validators.Admin;
using Xunit;

namespace Staxs.Wallet.Tests.Validators;

public class TopUpRequestValidatorTests
{
    private readonly TopUpRequestValidator _validator = new();

    [Fact]
    public void Validate_WithValidRequest_ShouldBeValid()
    {
        // Arrange
        var request = new TopUpRequest
        {
            UserId = Guid.NewGuid(),
            Currency = "USD",
            Amount = 100.50m,
            Description = "Test top-up"
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    [Fact]
    public void Validate_WithEmptyUserId_ShouldBeInvalid()
    {
        // Arrange
        var request = new TopUpRequest
        {
            UserId = Guid.Empty,
            Currency = "USD",
            Amount = 100.00m
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage == "User ID is required");
    }

    [Fact]
    public void Validate_WithEmptyCurrency_ShouldBeInvalid()
    {
        // Arrange
        var request = new TopUpRequest
        {
            UserId = Guid.NewGuid(),
            Currency = "",
            Amount = 100.00m
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage == "Currency is required");
    }

    [Theory]
    [InlineData("USD")]
    [InlineData("EUR")]
    [InlineData("BTC")]
    [InlineData("usd")]
    [InlineData("eur")]
    [InlineData("btc")]
    public void Validate_WithValidCurrency_ShouldBeValid(string currency)
    {
        // Arrange
        var request = new TopUpRequest
        {
            UserId = Guid.NewGuid(),
            Currency = currency,
            Amount = 100.00m
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("INVALID")]
    [InlineData("GBP")]
    [InlineData("XYZ")]
    public void Validate_WithInvalidCurrency_ShouldBeInvalid(string currency)
    {
        // Arrange
        var request = new TopUpRequest
        {
            UserId = Guid.NewGuid(),
            Currency = currency,
            Amount = 100.00m
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage == "Currency must be BTC, USD, or EUR");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-0.01)]
    public void Validate_WithZeroOrNegativeAmount_ShouldBeInvalid(decimal amount)
    {
        // Arrange
        var request = new TopUpRequest
        {
            UserId = Guid.NewGuid(),
            Currency = "USD",
            Amount = amount
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage == "Amount must be greater than zero");
    }

    [Fact]
    public void Validate_WithExcessiveAmount_ShouldBeInvalid()
    {
        // Arrange
        var request = new TopUpRequest
        {
            UserId = Guid.NewGuid(),
            Currency = "USD",
            Amount = 100_000_001m // Over the limit
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage == "Amount cannot exceed 100,000,000");
    }

    [Fact]
    public void Validate_WithValidAmountAtLimit_ShouldBeValid()
    {
        // Arrange
        var request = new TopUpRequest
        {
            UserId = Guid.NewGuid(),
            Currency = "USD",
            Amount = 100_000_000m // Exactly at the limit
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_WithDescriptionOverLimit_ShouldBeInvalid()
    {
        // Arrange
        var longDescription = new string('x', 501); // Over 500 characters
        var request = new TopUpRequest
        {
            UserId = Guid.NewGuid(),
            Currency = "USD",
            Amount = 100.00m,
            Description = longDescription
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage == "Description cannot exceed 500 characters");
    }

    [Fact]
    public void Validate_WithDescriptionAtLimit_ShouldBeValid()
    {
        // Arrange
        var validDescription = new string('x', 500); // Exactly 500 characters
        var request = new TopUpRequest
        {
            UserId = Guid.NewGuid(),
            Currency = "USD",
            Amount = 100.00m,
            Description = validDescription
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_WithNullDescription_ShouldBeValid()
    {
        // Arrange
        var request = new TopUpRequest
        {
            UserId = Guid.NewGuid(),
            Currency = "USD",
            Amount = 100.00m,
            Description = null!
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_WithEmptyDescription_ShouldBeValid()
    {
        // Arrange
        var request = new TopUpRequest
        {
            UserId = Guid.NewGuid(),
            Currency = "USD",
            Amount = 100.00m,
            Description = ""
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeTrue();
    }
}