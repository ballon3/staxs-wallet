using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Staxs.Wallet.Api.Controllers;
using Staxs.Wallet.Application.DTOs.Admin;
using Staxs.Wallet.Application.Services;
using System.Security.Claims;
using Xunit;

namespace Staxs.Wallet.Tests.Controllers;

public class AdminControllerTests
{
    private readonly Mock<IAdminService> _adminServiceMock;
    private readonly Mock<ILogger<AdminController>> _loggerMock;
    private readonly AdminController _controller;
    private readonly Guid _adminUserId = Guid.NewGuid();

    public AdminControllerTests()
    {
        _adminServiceMock = new Mock<IAdminService>();
        _loggerMock = new Mock<ILogger<AdminController>>();
        _controller = new AdminController(_adminServiceMock.Object, _loggerMock.Object);

        // Setup user context with admin user ID
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, _adminUserId.ToString())
        };
        var identity = new ClaimsIdentity(claims, "TestAuth");
        var principal = new ClaimsPrincipal(identity);
        
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = principal }
        };
    }

    #region GetAllUsers Tests

    [Fact]
    public async Task GetAllUsers_WithAdminUser_ShouldReturnUsers()
    {
        // Arrange
        var expectedUsers = new List<AdminUserDto>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Username = "user1",
                Email = "user1@test.com",
                Role = "User",
                Status = "Active",
                IsFrozen = false,
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Id = Guid.NewGuid(),
                Username = "admin",
                Email = "admin@test.com",
                Role = "Admin",
                Status = "Active",
                IsFrozen = false,
                CreatedAt = DateTime.UtcNow
            }
        };

        _adminServiceMock.Setup(x => x.GetAllUsersAsync(_adminUserId))
                        .ReturnsAsync(expectedUsers);

        // Act
        var result = await _controller.GetAllUsers();

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var users = okResult.Value.Should().BeAssignableTo<List<AdminUserDto>>().Subject;
        users.Should().HaveCount(2);
        users.Should().Contain(u => u.Username == "user1");
        users.Should().Contain(u => u.Username == "admin");

        _adminServiceMock.Verify(x => x.GetAllUsersAsync(_adminUserId), Times.Once);
    }

    [Fact]
    public async Task GetAllUsers_WhenServiceThrowsUnauthorized_ShouldPropagateException()
    {
        // Arrange
        _adminServiceMock.Setup(x => x.GetAllUsersAsync(_adminUserId))
                        .ThrowsAsync(new UnauthorizedAccessException("Only administrators can view all users"));

        // Act & Assert
        var act = () => _controller.GetAllUsers();
        await act.Should().ThrowAsync<UnauthorizedAccessException>()
                 .WithMessage("Only administrators can view all users");
    }

    #endregion

    #region TopUpUser Tests

    [Fact]
    public async Task TopUpUser_WithValidRequest_ShouldReturnSuccess()
    {
        // Arrange
        var request = new TopUpRequest
        {
            UserId = Guid.NewGuid(),
            Currency = "USD",
            Amount = 100.00m,
            Description = "Test top-up"
        };

        var expectedResponse = new TopUpResponse
        {
            Success = true,
            TransactionId = Guid.NewGuid(),
            NewBalance = 250.00m
        };

        _adminServiceMock.Setup(x => x.TopUpUserAccountAsync(_adminUserId, request))
                        .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.TopUpUser(request);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeAssignableTo<TopUpResponse>().Subject;
        response.Should().BeEquivalentTo(expectedResponse);

        _adminServiceMock.Verify(x => x.TopUpUserAccountAsync(_adminUserId, request), Times.Once);
    }

    [Fact]
    public async Task TopUpUser_WhenServiceThrowsArgumentException_ShouldPropagateException()
    {
        // Arrange
        var request = new TopUpRequest
        {
            UserId = Guid.NewGuid(),
            Currency = "INVALID",
            Amount = 100.00m
        };

        _adminServiceMock.Setup(x => x.TopUpUserAccountAsync(_adminUserId, request))
                        .ThrowsAsync(new ArgumentException("Invalid currency: INVALID"));

        // Act & Assert
        var act = () => _controller.TopUpUser(request);
        await act.Should().ThrowAsync<ArgumentException>()
                 .WithMessage("Invalid currency: INVALID");
    }

    #endregion

    #region BanUser Tests

    [Fact]
    public async Task BanUser_WithValidUserId_ShouldReturnSuccess()
    {
        // Arrange
        var targetUserId = Guid.NewGuid();
        var expectedResponse = new UserActionResponse
        {
            Success = true,
            Message = "User testuser has been banned successfully"
        };

        _adminServiceMock.Setup(x => x.BanUserAsync(_adminUserId, targetUserId))
                        .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.BanUser(targetUserId);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeAssignableTo<UserActionResponse>().Subject;
        response.Should().BeEquivalentTo(expectedResponse);

        _adminServiceMock.Verify(x => x.BanUserAsync(_adminUserId, targetUserId), Times.Once);
    }

    [Fact]
    public async Task BanUser_WhenServiceThrowsInvalidOperation_ShouldPropagateException()
    {
        // Arrange
        var targetUserId = Guid.NewGuid();
        _adminServiceMock.Setup(x => x.BanUserAsync(_adminUserId, targetUserId))
                        .ThrowsAsync(new InvalidOperationException("Cannot ban another administrator"));

        // Act & Assert
        var act = () => _controller.BanUser(targetUserId);
        await act.Should().ThrowAsync<InvalidOperationException>()
                 .WithMessage("Cannot ban another administrator");
    }

    #endregion

    #region UnbanUser Tests

    [Fact]
    public async Task UnbanUser_WithValidUserId_ShouldReturnSuccess()
    {
        // Arrange
        var targetUserId = Guid.NewGuid();
        var expectedResponse = new UserActionResponse
        {
            Success = true,
            Message = "User testuser has been unbanned successfully"
        };

        _adminServiceMock.Setup(x => x.UnbanUserAsync(_adminUserId, targetUserId))
                        .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.UnbanUser(targetUserId);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeAssignableTo<UserActionResponse>().Subject;
        response.Should().BeEquivalentTo(expectedResponse);

        _adminServiceMock.Verify(x => x.UnbanUserAsync(_adminUserId, targetUserId), Times.Once);
    }

    [Fact]
    public async Task UnbanUser_WhenUserNotBanned_ShouldReturnFailure()
    {
        // Arrange
        var targetUserId = Guid.NewGuid();
        var expectedResponse = new UserActionResponse
        {
            Success = false,
            Message = "User is not currently banned"
        };

        _adminServiceMock.Setup(x => x.UnbanUserAsync(_adminUserId, targetUserId))
                        .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.UnbanUser(targetUserId);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeAssignableTo<UserActionResponse>().Subject;
        response.Should().BeEquivalentTo(expectedResponse);
    }

    #endregion

    #region FreezeUser Tests

    [Fact]
    public async Task FreezeUser_WithValidUserId_ShouldReturnSuccess()
    {
        // Arrange
        var targetUserId = Guid.NewGuid();
        var expectedResponse = new UserActionResponse
        {
            Success = true,
            Message = "User testuser has been frozen successfully"
        };

        _adminServiceMock.Setup(x => x.FreezeUserAsync(_adminUserId, targetUserId))
                        .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.FreezeUser(targetUserId);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeAssignableTo<UserActionResponse>().Subject;
        response.Should().BeEquivalentTo(expectedResponse);

        _adminServiceMock.Verify(x => x.FreezeUserAsync(_adminUserId, targetUserId), Times.Once);
    }

    [Fact]
    public async Task FreezeUser_WhenServiceThrowsInvalidOperation_ShouldPropagateException()
    {
        // Arrange
        var targetUserId = Guid.NewGuid();
        _adminServiceMock.Setup(x => x.FreezeUserAsync(_adminUserId, targetUserId))
                        .ThrowsAsync(new InvalidOperationException("Cannot freeze another administrator"));

        // Act & Assert
        var act = () => _controller.FreezeUser(targetUserId);
        await act.Should().ThrowAsync<InvalidOperationException>()
                 .WithMessage("Cannot freeze another administrator");
    }

    #endregion

    #region UnfreezeUser Tests

    [Fact]
    public async Task UnfreezeUser_WithValidUserId_ShouldReturnSuccess()
    {
        // Arrange
        var targetUserId = Guid.NewGuid();
        var expectedResponse = new UserActionResponse
        {
            Success = true,
            Message = "User testuser has been unfrozen successfully"
        };

        _adminServiceMock.Setup(x => x.UnfreezeUserAsync(_adminUserId, targetUserId))
                        .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.UnfreezeUser(targetUserId);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeAssignableTo<UserActionResponse>().Subject;
        response.Should().BeEquivalentTo(expectedResponse);

        _adminServiceMock.Verify(x => x.UnfreezeUserAsync(_adminUserId, targetUserId), Times.Once);
    }

    [Fact]
    public async Task UnfreezeUser_WhenUserNotFrozen_ShouldReturnFailure()
    {
        // Arrange
        var targetUserId = Guid.NewGuid();
        var expectedResponse = new UserActionResponse
        {
            Success = false,
            Message = "User is not currently frozen"
        };

        _adminServiceMock.Setup(x => x.UnfreezeUserAsync(_adminUserId, targetUserId))
                        .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.UnfreezeUser(targetUserId);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeAssignableTo<UserActionResponse>().Subject;
        response.Should().BeEquivalentTo(expectedResponse);
    }

    #endregion

    #region Authorization Tests

    [Fact]
    public void GetCurrentUserId_WithNoUserIdClaim_ShouldThrowUnauthorizedException()
    {
        // Arrange
        var controller = new AdminController(_adminServiceMock.Object, _loggerMock.Object);
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal() }
        };

        // Act & Assert
        var act = () => controller.GetAllUsers();
        act.Should().ThrowAsync<UnauthorizedAccessException>()
           .WithMessage("User ID not found in token");
    }

    [Fact]
    public void GetCurrentUserId_WithInvalidUserIdClaim_ShouldThrowUnauthorizedException()
    {
        // Arrange
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, "invalid-guid")
        };
        var identity = new ClaimsIdentity(claims, "TestAuth");
        var principal = new ClaimsPrincipal(identity);
        
        var controller = new AdminController(_adminServiceMock.Object, _loggerMock.Object);
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = principal }
        };

        // Act & Assert
        var act = () => controller.GetAllUsers();
        act.Should().ThrowAsync<UnauthorizedAccessException>()
           .WithMessage("User ID not found in token");
    }

    #endregion
}