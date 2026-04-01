using FluentAssertions;
using FluentValidation.TestHelper;
using Staxs.Wallet.Application.DTOs.Auth;
using Staxs.Wallet.Application.Validators.Auth;
using Xunit;

namespace Staxs.Wallet.Tests.Validators;

public class RegisterRequestValidatorTests
{
    private readonly RegisterRequestValidator _validator;

    public RegisterRequestValidatorTests()
    {
        _validator = new RegisterRequestValidator();
    }

    [Fact]
    public void Register_WithValidData_ShouldPassValidation()
    {
        // Arrange
        var request = new RegisterRequest
        {
            Email = "test@example.com",
            Username = "testuser",
            Password = "Password123!"
        };

        // Act
        var result = _validator.TestValidate(request);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("", "Email is required")]
    [InlineData("invalid-email", "Email must be a valid email address")]
    [InlineData("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa@test.com", "Email must not exceed 254 characters")]
    public void Register_WithInvalidEmail_ShouldHaveValidationError(string email, string expectedError)
    {
        // Arrange
        var request = new RegisterRequest
        {
            Email = email,
            Username = "testuser", 
            Password = "Password123!"
        };

        // Act
        var result = _validator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Email)
              .WithErrorMessage(expectedError);
    }

    [Theory]
    [InlineData("", "Username is required")]
    [InlineData("a", "Username must be between 2 and 50 characters")]
    [InlineData("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa", "Username must be between 2 and 50 characters")]
    [InlineData("user@name", "Username can only contain letters, numbers, dots, hyphens, and underscores")]
    public void Register_WithInvalidUsername_ShouldHaveValidationError(string username, string expectedError)
    {
        // Arrange
        var request = new RegisterRequest
        {
            Email = "test@example.com",
            Username = username,
            Password = "Password123!"
        };

        // Act
        var result = _validator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Username)
              .WithErrorMessage(expectedError);
    }

    [Theory]
    [InlineData("", "Password is required")]
    [InlineData("short", "Password must be at least 8 characters long")]
    [InlineData("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa", "Password must not exceed 128 characters")]
    [InlineData("password", "Password must contain at least one lowercase letter, one uppercase letter, one digit, and one special character")]
    [InlineData("PASSWORD123!", "Password must contain at least one lowercase letter, one uppercase letter, one digit, and one special character")]
    [InlineData("Password", "Password must contain at least one lowercase letter, one uppercase letter, one digit, and one special character")]
    [InlineData("Password123", "Password must contain at least one lowercase letter, one uppercase letter, one digit, and one special character")]
    public void Register_WithInvalidPassword_ShouldHaveValidationError(string password, string expectedError)
    {
        // Arrange
        var request = new RegisterRequest
        {
            Email = "test@example.com",
            Username = "testuser",
            Password = password
        };

        // Act
        var result = _validator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Password)
              .WithErrorMessage(expectedError);
    }
}