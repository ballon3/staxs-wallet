# Staxs Wallet Backend API

A multi-currency digital wallet backend built with ASP.NET Core 10, Entity Framework Core, and PostgreSQL. Features JWT authentication, Clean Architecture, and comprehensive testing.

## 🏗️ Architecture

- **Clean Architecture** (4-layer design)
- **Domain Layer**: Core entities and business rules
- **Application Layer**: Service interfaces and DTOs  
- **Infrastructure Layer**: EF Core, database, concrete services
- **API Layer**: Controllers, middleware, configuration

## 🚀 Tech Stack

- **Framework**: ASP.NET Core 10
- **Database**: PostgreSQL with EF Core
- **Authentication**: JWT Bearer tokens with bcrypt password hashing
- **Testing**: xUnit, FluentAssertions, Moq
- **Documentation**: Swagger/OpenAPI

## 📋 Prerequisites

- **.NET 10 SDK** - [Download](https://dotnet.microsoft.com/download/dotnet/10.0)
- **PostgreSQL 12+** - [Download](https://www.postgresql.org/download/)
- **Git** - [Download](https://git-scm.com/downloads)

## ⚙️ Local Development Setup

### 1. Clone and Navigate
```bash
git clone <repository-url>
cd staxs-wallet/apps/api
```

### 2. Database Setup

#### Option A: Docker PostgreSQL (Recommended)
```bash
# Start PostgreSQL container
docker run --name staxs-postgres \
  -e POSTGRES_DB=staxs_wallet_dev \
  -e POSTGRES_USER=staxs_user \
  -e POSTGRES_PASSWORD=testpass \
  -p 5432:5432 \
  -d postgres:15

# Verify connection
docker exec -it staxs-postgres psql -U staxs_user -d staxs_wallet_dev -c "SELECT version();"
```

#### Option B: Local PostgreSQL Installation
```bash
# Create database and user
sudo -u postgres psql
CREATE DATABASE staxs_wallet_dev;
CREATE USER staxs_user WITH PASSWORD 'testpass';
GRANT ALL PRIVILEGES ON DATABASE staxs_wallet_dev TO staxs_user;
\q
```

### 3. Configuration

#### appsettings.Development.json
The following configuration should already exist:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=staxs_wallet_dev;Username=staxs_user;Password=testpass"
  },
  "JWT": {
    "SecretKey": "oJs9TeURaqVz0ZVigdudcuLBdMRW2pdQQyjBlzm/HKk=",
    "Issuer": "StaxsWallet",
    "Audience": "StaxsWalletUsers",
    "ExpiresInMinutes": 60
  }
}
```

### 4. Install Dependencies
```bash
# Restore NuGet packages
dotnet restore
```

### 5. Database Migrations

#### Run Migrations
```bash
# Apply migrations to create database schema
dotnet ef database update --project Staxs.Wallet.Api

# Alternative: Apply migrations with explicit context
dotnet ef database update --project Staxs.Wallet.Api --context AppDbContext
```

#### Create New Migration (when making schema changes)
```bash
# Add new migration
dotnet ef migrations add <MigrationName> --project Staxs.Wallet.Api --context AppDbContext

# Example: Adding new entity
dotnet ef migrations add AddUserPreferences --project Staxs.Wallet.Api --context AppDbContext
```

#### Migration Management Commands
```bash
# View migration history
dotnet ef migrations list --project Staxs.Wallet.Api

# Remove last migration (if not applied)
dotnet ef migrations remove --project Staxs.Wallet.Api

# Generate SQL script from migrations
dotnet ef migrations script --project Staxs.Wallet.Api

# Reset database (removes all data)
dotnet ef database drop --project Staxs.Wallet.Api
dotnet ef database update --project Staxs.Wallet.Api
```

### 6. Build and Run

#### Development Mode
```bash
# Build the solution
dotnet build

# Run the API (with hot reload)
dotnet run --project Staxs.Wallet.Api

# Alternative: Run with watch (auto-restart on changes)  
dotnet watch --project Staxs.Wallet.Api
```

The API will be available at:
- **HTTP**: http://localhost:5000
- **HTTPS**: https://localhost:5001
- **Swagger UI**: https://localhost:5001/swagger

#### Production Mode
```bash
# Build for production
dotnet build --configuration Release

# Run in production mode
dotnet run --project Staxs.Wallet.Api --configuration Release
```

## 📊 Database Schema

### Core Entities
- **Users**: Authentication and user management
- **WalletAccounts**: Multi-currency balance tracking (BTC, USD, EUR)
- **Transactions**: Complete transaction ledger
- **Workspaces**: Team collaboration spaces
- **Bounties**: Reward management system
- **ExchangeRates**: Currency conversion rates
- **AdminActions**: Audit trail for administrative actions

### Seeded Data
The application automatically seeds:
- **1 Admin User**: `admin@staxs.dev` / `Admin123!`
- **3 Demo Users**: Various test accounts
- **Wallet Accounts**: BTC/USD/EUR accounts for all users  
- **Exchange Rates**: Mock conversion rates

## 🧪 Testing

### Unit Tests (26 tests)
```bash
# Run all unit tests
dotnet test --filter "Category!=Integration"

# Run specific service tests
dotnet test --filter "AuthServiceTests"
dotnet test --filter "WalletServiceTests"

# Run with coverage
dotnet test --collect:"XPlat Code Coverage"
```

### Integration Tests (16 tests)
```bash
# Run all integration tests
dotnet test --filter "Category=Integration"

# Run specific integration test class
dotnet test --filter "AuthIntegrationTests"

# Run single integration test
dotnet test --filter "Register_WithValidData_ShouldReturnSuccessAndCreateUser"

# Run with detailed logging
dotnet test --filter "Category=Integration" --logger "console;verbosity=detailed"
```

### All Tests
```bash
# Run complete test suite
dotnet test

# Run with summary output
dotnet test --verbosity normal

# Run tests in parallel
dotnet test --parallel
```

### Test Database
- Integration tests use **InMemory database** (automatic setup)
- Unit tests use **mocked dependencies** (no database required)
- Tests are **isolated** with unique database instances per fixture

## 🔧 API Endpoints

### Authentication
```
POST /api/auth/register    - Register new user
POST /api/auth/login       - User login  
GET  /api/auth/me          - Get current user profile
```

### Dashboard
```
GET  /api/dashboard        - Get wallet overview (requires auth)
```

### Health Check
```
GET  /health               - Application health status
```

### Swagger Documentation
Visit `https://localhost:5001/swagger` for interactive API documentation.

## 🔒 Security Features

- **JWT Authentication**: Stateless token-based auth
- **bcrypt Password Hashing**: Secure password storage  
- **CORS Configuration**: Cross-origin request handling
- **HTTPS Enforcement**: Secure transport layer
- **Input Validation**: Request/response validation
- **Role-based Authorization**: Admin/User access control

## 📝 Development Workflow

### 1. Making Changes
```bash
# Create feature branch
git checkout -b feature/your-feature-name

# Make changes, run tests
dotnet test

# Build and verify
dotnet build
dotnet run --project Staxs.Wallet.Api
```

### 2. Database Changes
```bash
# 1. Update entity models in Staxs.Wallet.Domain/Entities/
# 2. Update DbContext configuration if needed
# 3. Create and apply migration
dotnet ef migrations add YourMigrationName --project Staxs.Wallet.Api
dotnet ef database update --project Staxs.Wallet.Api
```

### 3. Adding New Features
```bash
# 1. Add service interface in Staxs.Wallet.Application/Services/
# 2. Implement service in Staxs.Wallet.Infrastructure/Services/  
# 3. Add controller in Staxs.Wallet.Api/Controllers/
# 4. Register service in Program.cs
# 5. Add tests in Staxs.Wallet.Tests/
```

## 🐛 Troubleshooting

### Database Connection Issues
```bash
# Verify PostgreSQL is running
docker ps  # or pg_ctl status

# Test connection
psql -h localhost -p 5432 -U staxs_user -d staxs_wallet_dev

# Reset database
dotnet ef database drop --project Staxs.Wallet.Api --force
dotnet ef database update --project Staxs.Wallet.Api
```

### Migration Issues
```bash
# View current migration status
dotnet ef migrations list --project Staxs.Wallet.Api

# Force migration reset (destructive)
dotnet ef database drop --project Staxs.Wallet.Api --force
dotnet ef migrations remove --project Staxs.Wallet.Api
dotnet ef migrations add InitialCreate --project Staxs.Wallet.Api
dotnet ef database update --project Staxs.Wallet.Api
```

### Test Failures
```bash
# Clean and rebuild
dotnet clean
dotnet build

# Run specific failing test with verbose output
dotnet test --filter "TestMethodName" --logger "console;verbosity=detailed"

# Check test database setup
# Integration tests use InMemory database - no manual setup required
```

### Common Port Issues
```bash
# If port 5000/5001 is busy, update launchSettings.json
# Or specify different ports:
dotnet run --project Staxs.Wallet.Api --urls "https://localhost:7000;http://localhost:7001"
```

## 📚 Additional Resources

- [Entity Framework Core Documentation](https://docs.microsoft.com/en-us/ef/core/)
- [ASP.NET Core Documentation](https://docs.microsoft.com/en-us/aspnet/core/)
- [JWT Authentication Guide](https://jwt.io/introduction/)
- [xUnit Testing Framework](https://xunit.net/docs/getting-started/netcore/cmdline)

## 📄 License

This project is part of the Staxs Wallet assessment and is intended for evaluation purposes.

---

## 🚀 Quick Start Commands

```bash
# Complete setup from scratch
git clone <repo> && cd staxs-wallet/apps/api
docker run --name staxs-postgres -e POSTGRES_DB=staxs_wallet_dev -e POSTGRES_USER=staxs_user -e POSTGRES_PASSWORD=testpass -p 5432:5432 -d postgres:15
dotnet restore
dotnet ef database update --project Staxs.Wallet.Api  
dotnet test
dotnet run --project Staxs.Wallet.Api

# Open https://localhost:5001/swagger
```

Ready to build the future of digital wallets! 🏦✨