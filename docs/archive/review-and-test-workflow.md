# Code Review and Unit Test Workflow

## Overview
This document outlines the automated code review and unit testing setup for Staxs Wallet backend development. This includes both the learning-focused workflow and the new `review-and-test` agent for production-quality incremental PRs.

## Automated Code Review Process

### 1. Use the Review Agents

#### Learning-Focused Review (Subagent)
For learning and exploration:

```bash
# Use the subagent for code education and feedback
# This provides detailed explanations of C# patterns
```

#### Production-Quality Review and Testing (Primary Agent)
For creating incremental PRs and production improvements:

```bash
# Switch to the dedicated review-and-test agent
ocd review-and-test

# Example commands:
"Review the current backend codebase and create an improvement plan"
"Run all tests and analyze code coverage"
"Create a PR to improve error handling in AuthService" 
"Perform security review of authentication system"
```

The review-and-test agent specializes in:
- **Small, Focused PRs**: < 300 lines, single responsibility
- **Quality Gates**: Tests pass, coverage maintained, security clean
- **Incremental Improvements**: Security, performance, maintainability
- **Test Coverage**: Unit, integration, and performance testing

The review agent examines:
- **Code Quality**: Async/await patterns, exception handling, dependency injection
- **Architecture**: Clean Architecture adherence, separation of concerns
- **Security**: JWT handling, input validation, SQL injection prevention  
- **Testing**: Code testability and test coverage opportunities
- **Learning**: Modern C# features and .NET patterns

### 2. Run Unit Tests

Always run unit tests before committing:

```bash
cd apps/api

# Run all unit tests (excluding integration tests)
dotnet test Staxs.Wallet.Tests --filter "FullyQualifiedName!~Integration" --verbosity minimal

# Run specific test class
dotnet test --filter "AuthServiceTests"

# Run with detailed output for debugging
dotnet test --verbosity detailed
```

### 3. Test Coverage Areas

Our current test suite covers:

#### Service Layer Tests (26 tests passing)
- **AuthService**: Registration, login, user profile retrieval
- **WalletService**: Wallet account creation, balance management  
- **Controller Layer**: HTTP request/response handling, JWT claims

#### Test Types Implemented:
- **Unit Tests**: Isolated component testing with mocked dependencies
- **Controller Tests**: API endpoint behavior and response formatting
- **Integration Tests**: Full application stack testing (needs DB provider fix)

### 4. Learning-Focused Test Structure

Each test file includes detailed comments explaining:

```csharp
/// <summary>
/// Test cases demonstrating C#/.NET learning concepts:
/// 
/// 1. **Dependency Injection & Mocking**: 
///    - Using Moq to mock dependencies
///    - Testing behavior without external dependencies
/// 
/// 2. **Entity Framework Testing**:
///    - Using In-Memory database for isolated testing
///    - Testing database operations without actual DB
/// 
/// 3. **Async/Await Testing**:
///    - All tests properly handle async operations
///    - Using Task.CompletedTask for void async mocks
/// </summary>
```

## Commit Workflow

### Recommended Git Workflow for Learning:

1. **Make Small, Focused Changes**
   ```bash
   # Work on one feature/improvement at a time
   # Example: Add password validation
   ```

2. **Run Review Agent**
   ```bash
   # Get feedback on your changes before committing
   # Review suggestions for improvements
   ```

3. **Run Tests**
   ```bash
   cd apps/api
   dotnet test Staxs.Wallet.Tests --filter "FullyQualifiedName!~Integration"
   ```

4. **Commit with Descriptive Messages**
   ```bash
   git add .
   git commit -m "feat: add password complexity validation
   
   - Add PasswordValidationAttribute with requirements
   - Ensure passwords have uppercase, lowercase, digit, special char
   - Add unit tests for password validation scenarios
   - Update RegisterRequest DTO with new validation"
   ```

5. **Update Learning Progress**
   ```bash
   # Update docs/build-state.md with what you learned
   # Note new C# features or patterns discovered
   ```

## Learning-Focused Commit Examples

### Good Learning Commits:
- `feat: implement Result<T> pattern for better error handling`
- `refactor: extract BCrypt password hashing to interface for testability`  
- `test: add comprehensive unit tests for wallet account creation`
- `security: add rate limiting to authentication endpoints`
- `docs: document JWT token validation security considerations`

### Test-Driven Development (TDD) Approach:
1. Write failing test first
2. Implement minimal code to pass test
3. Run review agent to get improvement suggestions
4. Refactor based on feedback
5. Commit with learning notes

## Current Test Statistics

```
✅ Unit Tests: 26/26 passing
- AuthService: 10 tests
- WalletService: 8 tests  
- AuthController: 8 tests

⚠️ Integration Tests: Need DB provider fix
- Full API stack testing
- End-to-end authentication flows

📊 Coverage: High coverage of core business logic
```

## Key C# Learning Areas Covered in Tests

1. **Dependency Injection**: Proper DI container usage and mocking
2. **Async/Await**: Correct async patterns and Task handling
3. **Entity Framework**: Database operations and in-memory testing
4. **Authentication**: JWT generation, claims handling, authorization
5. **Exception Handling**: Custom exceptions and error responses
6. **LINQ**: Database queries and collection operations
7. **Fluent Assertions**: Modern test assertion patterns
8. **Moq Framework**: Advanced mocking and verification

## Next Steps for Enhanced Learning

1. **Fix Integration Tests**: Resolve database provider conflicts
2. **Add Performance Tests**: Benchmark critical operations
3. **Add Security Tests**: Penetration testing for auth endpoints
4. **Add Architecture Tests**: Enforce Clean Architecture rules
5. **Add Mutation Tests**: Ensure test quality with mutation testing

## Production PR Workflow with review-and-test Agent

### Creating Incremental PRs

The `review-and-test` agent creates production-ready PRs following this process:

1. **Analysis**: Code review, test coverage, security scan
2. **Planning**: Prioritize issues, break into small PRs  
3. **Implementation**: Make focused improvements with tests
4. **Quality Gate**: All tests pass, coverage maintained
5. **Documentation**: Update relevant docs and changelog

### PR Size Guidelines
- **< 300 lines changed** (excluding tests)
- **Single responsibility** per PR
- **Self-contained** and independently reviewable
- **Well-tested** with appropriate coverage

### Quality Standards
All PRs must meet:
- Code Coverage > 80% for new code
- No security vulnerabilities 
- No performance regression
- All tests passing
- Documentation updated

This workflow ensures you:
- Learn C#/.NET best practices incrementally  
- Get immediate feedback on code quality
- Build confidence with comprehensive testing
- Understand modern .NET development patterns
- Follow industry-standard development practices
- **Create production-ready, reviewable PRs with the review-and-test agent**
