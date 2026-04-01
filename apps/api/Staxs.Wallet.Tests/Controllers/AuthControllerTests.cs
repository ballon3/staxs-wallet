using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Staxs.Wallet.Api.Controllers;
using Staxs.Wallet.Application.DTOs.Auth;
using Staxs.Wallet.Application.Services;
using System.Security.Claims;
using Xunit;

namespace Staxs.Wallet.Tests.Controllers;

public class AuthControllerTests
{
    private readonly Mock<IAuthService> _authServiceMock;
    private readonly Mock<IValidator<RegisterRequest>> _registerValidatorMock;
    private readonly Mock<IValidator<LoginRequest>> _loginValidatorMock;
    private readonly Mock<IValidator<GoogleLoginRequest>> _googleLoginValidatorMock;
    private readonly Mock<ILogger<AuthController>> _loggerMock;
    private readonly AuthController _controller;

    public AuthControllerTests()
    {
        _authServiceMock = new Mock<IAuthService>();
        _registerValidatorMock = new Mock<IValidator<RegisterRequest>>();
        _loginValidatorMock = new Mock<IValidator<LoginRequest>>();
        _googleLoginValidatorMock = new Mock<IValidator<GoogleLoginRequest>>();
        _loggerMock = new Mock<ILogger<AuthController>>();
        _controller = new AuthController(
            _authServiceMock.Object, 
            _registerValidatorMock.Object, 
            _loginValidatorMock.Object,
            _googleLoginValidatorMock.Object,
            _loggerMock.Object);
        
        // Setup validators to return success by default
        _registerValidatorMock.Setup(v => v.ValidateAsync(It.IsAny<RegisterRequest>(), default))
            .ReturnsAsync(new ValidationResult());
        _loginValidatorMock.Setup(v => v.ValidateAsync(It.IsAny<LoginRequest>(), default))
            .ReturnsAsync(new ValidationResult());
        _googleLoginValidatorMock.Setup(v => v.ValidateAsync(It.IsAny<GoogleLoginRequest>(), default))
            .ReturnsAsync(new ValidationResult());
    }

    [Fact]
    public async Task Register_WithValidRequest_ShouldReturnOkWithAuthResponse()
    {
        // Arrange
        var request = new RegisterRequest
        {
            Email = "test@example.com",
            Username = "testuser",
            Password = "TestPassword123!"
        };

        var expectedResponse = new AuthResponse
        {
            Token = "jwt-token",
            User = new UserDto
            {
                Id = Guid.NewGuid(),
                Email = request.Email,
                Username = request.Username,
                Role = "User"
            }
        };

        _authServiceMock.Setup(x => x.RegisterAsync(request))
                       .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.Register(request);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        var okResult = result.Result as OkObjectResult;
        okResult!.Value.Should().BeEquivalentTo(expectedResponse);

        _authServiceMock.Verify(x => x.RegisterAsync(request), Times.Once);
    }

    [Fact]
    public async Task Register_WithServiceException_ShouldReturnBadRequest()
    {
        // Arrange
        var request = new RegisterRequest
        {
            Email = "test@example.com",
            Username = "testuser",
            Password = "TestPassword123!"
        };

        var exceptionMessage = "User with this email already exists";
        _authServiceMock.Setup(x => x.RegisterAsync(request))
                       .ThrowsAsync(new InvalidOperationException(exceptionMessage));

        // Act
        var result = await _controller.Register(request);

        // Assert
        result.Result.Should().BeOfType<BadRequestObjectResult>();
        var badRequestResult = result.Result as BadRequestObjectResult;
        
        var responseObj = badRequestResult!.Value as object;
        responseObj.Should().BeEquivalentTo(new { message = exceptionMessage });
    }

    [Fact]
    public async Task Login_WithValidCredentials_ShouldReturnOkWithAuthResponse()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = "test@example.com",
            Password = "TestPassword123!"
        };

        var expectedResponse = new AuthResponse
        {
            Token = "jwt-token",
            User = new UserDto
            {
                Id = Guid.NewGuid(),
                Email = request.Email,
                Username = "testuser",
                Role = "User"
            }
        };

        _authServiceMock.Setup(x => x.LoginAsync(request))
                       .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.Login(request);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        var okResult = result.Result as OkObjectResult;
        okResult!.Value.Should().BeEquivalentTo(expectedResponse);

        _authServiceMock.Verify(x => x.LoginAsync(request), Times.Once);
    }

    [Fact]
    public async Task Login_WithInvalidCredentials_ShouldReturnUnauthorized()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = "test@example.com",
            Password = "WrongPassword"
        };

        var exceptionMessage = "Invalid email or password";
        _authServiceMock.Setup(x => x.LoginAsync(request))
                       .ThrowsAsync(new UnauthorizedAccessException(exceptionMessage));

        // Act
        var result = await _controller.Login(request);

        // Assert
        result.Result.Should().BeOfType<UnauthorizedObjectResult>();
        var unauthorizedResult = result.Result as UnauthorizedObjectResult;
        
        var responseObj = unauthorizedResult!.Value as object;
        responseObj.Should().BeEquivalentTo(new { message = exceptionMessage });
    }

    [Fact]
    public async Task GetMe_WithValidToken_ShouldReturnUserProfile()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var expectedProfile = new UserProfileDto
        {
            Id = userId,
            Email = "test@example.com",
            Username = "testuser",
            Role = "User",
            Status = "Active",
            IsFrozen = false
        };

        _authServiceMock.Setup(x => x.GetUserProfileAsync(userId))
                       .ReturnsAsync(expectedProfile);

        // Setup the User claims to simulate authenticated request
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId.ToString()),
            new(ClaimTypes.Email, "test@example.com"),
            new(ClaimTypes.Name, "testuser"),
            new(ClaimTypes.Role, "User")
        };
        var identity = new ClaimsIdentity(claims, "Test");
        var principal = new ClaimsPrincipal(identity);

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = principal
            }
        };

        // Act
        var result = await _controller.GetMe();

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        var okResult = result.Result as OkObjectResult;
        okResult!.Value.Should().BeEquivalentTo(expectedProfile);

        _authServiceMock.Verify(x => x.GetUserProfileAsync(userId), Times.Once);
    }

    [Fact]
    public async Task GetMe_WithInvalidToken_ShouldReturnUnauthorized()
    {
        // Arrange - Setup controller without valid user claims
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal() // Empty principal (no claims)
            }
        };

        // Act
        var result = await _controller.GetMe();

        // Assert
        result.Result.Should().BeOfType<UnauthorizedObjectResult>();
        var unauthorizedResult = result.Result as UnauthorizedObjectResult;
        
        var responseObj = unauthorizedResult!.Value as object;
        responseObj.Should().BeEquivalentTo(new { message = "Invalid token" });

        _authServiceMock.Verify(x => x.GetUserProfileAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task GetMe_WithInvalidUserId_ShouldReturnNotFound()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var exceptionMessage = "User not found";

        _authServiceMock.Setup(x => x.GetUserProfileAsync(userId))
                       .ThrowsAsync(new InvalidOperationException(exceptionMessage));

        // Setup valid claims
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId.ToString())
        };
        var identity = new ClaimsIdentity(claims, "Test");
        var principal = new ClaimsPrincipal(identity);

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = principal
            }
        };

        // Act
        var result = await _controller.GetMe();

        // Assert
        result.Result.Should().BeOfType<NotFoundObjectResult>();
        var notFoundResult = result.Result as NotFoundObjectResult;
        
        var responseObj = notFoundResult!.Value as object;
        responseObj.Should().BeEquivalentTo(new { message = exceptionMessage });
    }

    [Fact]
    public async Task GetMe_WithNonGuidUserId_ShouldReturnUnauthorized()
    {
        // Arrange - Setup claims with invalid GUID
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, "not-a-guid")
        };
        var identity = new ClaimsIdentity(claims, "Test");
        var principal = new ClaimsPrincipal(identity);

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = principal
            }
        };

        // Act
        var result = await _controller.GetMe();

        // Assert
        result.Result.Should().BeOfType<UnauthorizedObjectResult>();
        var unauthorizedResult = result.Result as UnauthorizedObjectResult;
        
        var responseObj = unauthorizedResult!.Value as object;
        responseObj.Should().BeEquivalentTo(new { message = "Invalid token" });

        _authServiceMock.Verify(x => x.GetUserProfileAsync(It.IsAny<Guid>()), Times.Never);
    }
}

/// <summary>
/// Test cases demonstrating C#/.NET learning concepts:
/// 
/// 1. **Controller Testing**:
///    - Testing ASP.NET Core MVC controllers
///    - Mocking service dependencies in controllers
///    - Testing different HTTP response types (Ok, BadRequest, Unauthorized, NotFound)
/// 
/// 2. **Claims-Based Authentication Testing**:
///    - Setting up ClaimsPrincipal for testing authenticated endpoints
///    - Testing JWT claim extraction (NameIdentifier, Email, Role)
///    - Testing authorization scenarios
/// 
/// 3. **ControllerContext Manipulation**:
///    - Setting up HttpContext for testing
///    - Simulating authenticated and unauthenticated requests
///    - Testing with different user contexts
/// 
/// 4. **Exception Handling in Controllers**:
///    - Testing how controllers handle service layer exceptions
///    - Different exception types mapped to appropriate HTTP responses
///    - Testing error message propagation
/// 
/// 5. **ActionResult Testing**:
///    - Working with ActionResult<T> return types
///    - Testing both success and error response paths
///    - Verifying response status codes and content
/// 
/// 6. **Object Comparison**:
///    - Using FluentAssertions for object equality testing
///    - Testing anonymous objects in responses
///    - Verifying complex object structures
/// 
/// 7. **Moq Verification**:
///    - Verifying service method calls
///    - Testing that methods are called with correct parameters
///    - Ensuring methods are not called in error scenarios
/// 
/// 8. **GUID Parsing**:
///    - Testing GUID conversion from string claims
///    - Handling invalid GUID formats
///    - Testing with empty or malformed identifiers
/// </summary>