# Quick Reference: Code Review & Testing

## 🚀 Quick Commands

### Run Code Review Agent
```bash
# In your terminal/IDE, use the task tool to run code-reviewer agent:
# Focus: Security, C# best practices, architecture, learning opportunities
```

### Run Unit Tests  
```bash
cd apps/api
dotnet test Staxs.Wallet.Tests --filter "FullyQualifiedName!~Integration"
```

### Build & Run API
```bash
cd apps/api/Staxs.Wallet.Api
ASPNETCORE_ENVIRONMENT=Development dotnet run
```

## 📊 Current Test Stats
- ✅ **26/26 Unit Tests Passing**
- 🔧 Integration Tests (needs DB provider fix)
- 📈 High coverage of core business logic

## 🎯 Learning Focus Areas

### Implemented & Tested:
- **Clean Architecture** (4-layer separation)
- **JWT Authentication** (registration, login, protected endpoints)
- **Entity Framework** (PostgreSQL, migrations, seeding)
- **Dependency Injection** (service registration, mocking)
- **Async/Await Patterns** (proper async implementation)
- **Exception Handling** (custom exceptions, error responses)
- **Input Validation** (DTOs, data annotations)
- **Password Security** (BCrypt hashing)

### Ready for Next Learning:
- **Result Pattern** (better error handling)
- **Repository Pattern** (better testability)  
- **Global Exception Middleware** (centralized error handling)
- **Rate Limiting** (security enhancement)
- **Audit Logging** (compliance & monitoring)

## 🔧 Development Workflow

1. **Make small focused changes**
2. **Run code review agent** → Get improvement suggestions
3. **Run unit tests** → Ensure nothing breaks
4. **Commit with learning notes** → Document what you learned
5. **Update build-state.md** → Track progress

## 📖 Test Examples to Learn From

### Service Testing Pattern:
```csharp
[Fact]
public async Task RegisterAsync_WithValidRequest_ShouldCreateUserAndWalletAccounts()
{
    // Arrange: Setup test data and mocks
    var request = new RegisterRequest { /* ... */ };
    _jwtServiceMock.Setup(x => x.GenerateToken(It.IsAny<User>())).Returns("token");
    
    // Act: Execute the method under test
    var result = await _authService.RegisterAsync(request);
    
    // Assert: Verify expected behavior
    result.Should().NotBeNull();
    result.User.Email.Should().Be(request.Email);
    _walletServiceMock.Verify(x => x.CreateWalletAccountsForUserAsync(It.IsAny<Guid>()), Times.Once);
}
```

### Controller Testing Pattern:
```csharp
[Fact] 
public async Task Register_WithValidRequest_ShouldReturnOkWithAuthResponse()
{
    // Arrange: Mock service dependencies
    _authServiceMock.Setup(x => x.RegisterAsync(request)).ReturnsAsync(expectedResponse);
    
    // Act: Call controller method
    var result = await _controller.Register(request);
    
    // Assert: Check HTTP response
    result.Result.Should().BeOfType<OkObjectResult>();
}
```

## 🎓 C# Features Demonstrated

- **Modern C# 11+**: Required members, nullable reference types, global using statements
- **Dependency Injection**: Constructor injection, service lifetimes, mocking
- **Entity Framework Core**: Code-first migrations, fluent API, in-memory testing
- **JWT Authentication**: Token generation, validation, claims-based authorization
- **Async/Await**: Proper async patterns throughout the application
- **LINQ**: Database queries, collection operations, method chaining
- **Exception Handling**: Custom exceptions, proper error propagation
- **Testing Frameworks**: xUnit, Moq, FluentAssertions, integration testing

This setup gives you a professional-grade learning environment for C#/.NET development! 🚀
