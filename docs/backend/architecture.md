# Backend Architecture

The Staxs Wallet backend is built with ASP.NET Core and follows a clean architecture pattern. The system handles multi-currency wallets with real financial transaction logic.

## Core System Design

The backend uses a **ledger-based approach** where every balance change creates a transaction record. This means your wallet balance isn't stored as a single number - instead, it's calculated from all the transactions affecting your account. This provides an audit trail and ensures data integrity.

```
User Account Creation → Auto-creates BTC, USD, EUR wallet accounts
Money Transfer → Creates debit transaction for sender + credit transaction for recipient  
Currency Conversion → Creates linked transactions showing the exchange
Admin Top-up → Creates credit transaction with admin audit record
```

## Project Structure

The C# solution has four projects that enforce separation of concerns:

### `Staxs.Wallet.Api`
This is the ASP.NET Core web application that handles HTTP requests. It contains:
- **Controllers** that define API endpoints 
- **Middleware** for authentication, error handling, and CORS
- **Program.cs** that configures the entire application
- **Entity Framework migrations** for database schema changes

### `Staxs.Wallet.Application` 
Defines interfaces and contracts for the business logic:
- **Service interfaces** like `IAuthService`, `IPaymentService`
- **DTOs** (data transfer objects) for API requests/responses
- **Validators** using FluentValidation for input checking

### `Staxs.Wallet.Infrastructure`
Implements the actual business logic and external integrations:
- **Concrete services** that implement the application interfaces
- **Database access** using Entity Framework Core
- **External API integrations** (CoinGecko, Google OAuth)
- **Background services** for automated tasks

### `Staxs.Wallet.Domain`
Contains the core business entities and rules:
- **Entity classes** like `User`, `WalletAccount`, `Transaction`
- **Enums** for currencies, transaction types, user roles
- **Business rules** that don't depend on external systems

## How Requests Flow Through the System

When a user sends money to another user:

1. **Controller** receives the HTTP POST request
2. **Authentication middleware** validates the JWT token
3. **FluentValidation** checks the request data is valid
4. **PaymentService** handles the business logic:
   - Checks sender has sufficient balance
   - Looks up recipient user account
   - Creates transaction records for both users
   - Updates account balances atomically
5. **Entity Framework** saves everything to PostgreSQL in a database transaction
6. **Controller** returns success response

If anything fails at any step, the database transaction is rolled back and no money moves.

## Database and Entity Framework

The system uses **PostgreSQL** as the database with **Entity Framework Core** as the ORM. Key design decisions:

### Multi-Currency Accounts
Each user gets three separate `WalletAccount` records automatically created on registration:
- One for Bitcoin (BTC)
- One for US Dollars (USD) 
- One for Euros (EUR)

### Transaction Model
All financial operations create `Transaction` records with:
- **Type**: Transfer, Conversion, BountyFunding, AdminCredit, etc.
- **From/To accounts**: Which wallets are affected
- **Amount and currency**: How much money moved
- **Reference group ID**: Links related transactions (like currency conversions)
- **Status**: Pending, Completed, Failed

### Audit Trail
Every admin action (freezing accounts, adding funds) creates an `AdminAction` record showing who did what when.

## External API Integrations

### CoinGecko for Market Data
The system fetches real-time Bitcoin prices and exchange rates from CoinGecko's API. The `CoinGeckoService` includes:
- **2-minute caching** to avoid hitting rate limits
- **Fallback data** when the API is unavailable
- **Background updates** to keep price data fresh

### Google OAuth Authentication
Users can sign in with Google accounts. The system validates Firebase ID tokens using Google's official library to ensure tokens are legitimate.

## Authentication and Security

### JWT Token Authentication
The system issues JWT tokens after successful login. These tokens:
- **Expire after 1 hour** (configurable)
- **Include user ID and role** as claims
- **Are stateless** - no server-side session storage needed

### Account Security States
Users can be in different security states:
- **Active**: Full access to all wallet operations
- **Frozen**: Can receive money but cannot send or convert
- **Banned**: Cannot log in at all

### Password Security
User passwords are hashed with **BCrypt** with a salt, so even database breaches don't expose plaintext passwords.

## Background Processing

The system runs background tasks using ASP.NET Core's hosted services:

### Inactive Account Monitor
Automatically freezes user accounts that haven't been active for a configurable number of days. This helps with security and compliance.

### Price Data Updates
Periodically fetches fresh market data from CoinGecko and updates the local database cache.

## Testing Strategy

The codebase has **172 automated tests** covering:
- **Unit tests** for business logic in services
- **Integration tests** that hit the actual database  
- **Controller tests** that test HTTP endpoints
- **External API tests** to ensure third-party integrations work

Tests use an in-memory database so they run fast and don't interfere with development data.

## Environment Configuration

The application loads configuration from:
1. **Environment variables** (for production secrets)
2. **`.env` files** (for local development)
3. **`appsettings.json`** (for default values)

This allows the same code to run locally with test data and in production with real API keys and database connections.

## Deployment

The system deploys to **Railway** as a Docker container. The `Dockerfile` builds the .NET application and includes health checks so Railway knows if the service is running properly.

Database migrations run automatically on startup, so schema changes deploy seamlessly with code changes.