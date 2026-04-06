# Staxs Wallet Backend Architecture Guide

*A comprehensive technical guide for developers, design engineers, and stakeholders*

## Table of Contents
- [System Overview](#system-overview)
- [Architecture Layers](#architecture-layers)
- [Business Domain Model](#business-domain-model)
- [Service Architecture](#service-architecture)
- [Data Flow Patterns](#data-flow-patterns)
- [External Integrations](#external-integrations)
- [Security & Configuration](#security--configuration)
- [Deployment Architecture](#deployment-architecture)

---

## System Overview

Staxs Wallet is a **multi-currency digital wallet and treasury system** built with **Clean Architecture** principles. The backend provides a comprehensive API for managing Bitcoin (BTC), US Dollars (USD), and Euros (EUR) across user accounts, workspaces, and collaborative bounty systems.

### Core Capabilities

```
┌─────────────────┬─────────────────┬─────────────────┬─────────────────┐
│   User Management   │   Multi-Currency    │     Payments        │     Admin           │
│                     │      Wallets        │                     │   Treasury          │
├─────────────────┼─────────────────┼─────────────────┼─────────────────┤
│ • Registration      │ • BTC/USD/EUR      │ • P2P Transfers     │ • Account Freezing  │
│ • Authentication    │ • Balance Tracking  │ • Currency Exchange │ • Fund Management   │
│ • Google OAuth      │ • Exchange Rates    │ • Transaction Logs  │ • User Actions      │
│ • Role Management   │ • Price History     │ • Workspace Bounty  │ • Audit Trails      │
└─────────────────┴─────────────────┴─────────────────┴─────────────────┘
```

### Technology Foundation

| Layer | Technology | Purpose |
|-------|------------|---------|
| **API** | ASP.NET Core 10.0 | HTTP endpoints, middleware, configuration |
| **Business Logic** | C# Services | Application logic and use cases |
| **Data Access** | Entity Framework Core | Database ORM and migrations |
| **Database** | PostgreSQL | Persistent data storage |
| **External APIs** | CoinGecko, Google OAuth | Real-time data and authentication |
| **Testing** | xUnit, FluentAssertions | Comprehensive test coverage |

---

## Architecture Layers

### Clean Architecture Implementation

The system follows **Clean Architecture** with strict dependency inversion, ensuring testability and maintainability:

```mermaid
graph TB
    A[API Layer<br/>Controllers & Middleware] --> B[Application Layer<br/>Service Interfaces & DTOs]
    B --> C[Infrastructure Layer<br/>Concrete Services & External APIs]
    C --> D[Domain Layer<br/>Entities & Business Rules]
    
    A -.-> D
    B -.-> D
    C -.-> D
    
    style D fill:#e1f5fe
    style B fill:#f3e5f5
    style C fill:#e8f5e8
    style A fill:#fff3e0
```

### 1. Domain Layer (Core Business)
**Location**: `Staxs.Wallet.Domain/`

**Responsibility**: Pure business logic with zero dependencies

```csharp
// Example: Core entities defining business rules
public class User 
{
    public UserRole Role { get; set; }     // Admin | User
    public UserStatus Status { get; set; } // Active | Banned | Suspended
    public bool IsFrozen { get; set; }     // Account freeze state
    // Business rule: Frozen users can't make transactions
}

public class WalletAccount 
{
    public Currency Currency { get; set; }  // BTC | USD | EUR
    public decimal Balance { get; set; }
    // Business rule: Each user has exactly one account per currency
}
```

**Key Components**:
- **Entities**: User, WalletAccount, Transaction, Workspace, Bounty
- **Enums**: Currency, TransactionType, UserRole, UserStatus
- **Configuration**: GoogleOAuthOptions for external service setup

### 2. Application Layer (Use Cases)
**Location**: `Staxs.Wallet.Application/`

**Responsibility**: Defines what the application does (interfaces only)

```csharp
// Example: Service contracts defining capabilities
public interface IPaymentService 
{
    Task<TransferResult> SendMoneyAsync(TransferRequest request);
    Task<List<TransactionDto>> GetPaymentHistoryAsync(Guid userId);
}

public interface IConversionService 
{
    Task<ConversionResult> ConvertCurrencyAsync(ConversionRequest request);
    Task<ExchangeRateDto> GetExchangeRateAsync(Currency from, Currency to);
}
```

**Key Components**:
- **Service Interfaces**: Auth, Wallet, Payment, Conversion, Admin
- **DTOs**: Request/response models for API communication
- **Validators**: FluentValidation rules for input validation

### 3. Infrastructure Layer (Implementation)
**Location**: `Staxs.Wallet.Infrastructure/`

**Responsibility**: Implements application interfaces and handles external concerns

```csharp
// Example: Concrete service implementation
public class PaymentService : IPaymentService 
{
    private readonly AppDbContext _context;
    private readonly ILogger<PaymentService> _logger;
    
    public async Task<TransferResult> SendMoneyAsync(TransferRequest request) 
    {
        // Atomic transaction implementation
        using var transaction = await _context.Database.BeginTransactionAsync();
        try 
        {
            // Update sender balance
            // Update recipient balance  
            // Create transaction records
            await transaction.CommitAsync();
        }
        catch { await transaction.RollbackAsync(); throw; }
    }
}
```

**Key Components**:
- **Services**: Concrete implementations of all application interfaces
- **Data Access**: Entity Framework DbContext and configurations
- **External APIs**: CoinGecko integration, Google OAuth validation
- **Background Services**: Automated monitoring and data sync

### 4. API Layer (Presentation)
**Location**: `Staxs.Wallet.Api/`

**Responsibility**: HTTP endpoints, middleware, and application configuration

```csharp
// Example: RESTful controller
[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase 
{
    [HttpPost("send")]
    [Authorize]
    public async Task<ActionResult<TransferResult>> SendMoney([FromBody] TransferRequest request) 
    {
        var result = await _paymentService.SendMoneyAsync(request);
        return Ok(result);
    }
}
```

**Key Components**:
- **Controllers**: RESTful API endpoints
- **Middleware**: Global exception handling, authentication
- **Configuration**: Dependency injection, database setup, CORS

---

## Business Domain Model

### Core Entities Relationship

```mermaid
erDiagram
    User ||--o{ WalletAccount : "owns"
    User ||--o{ Transaction : "initiates"
    User ||--o{ WorkspaceMember : "belongs to"
    
    WalletAccount ||--o{ Transaction : "involved in"
    Workspace ||--o{ WorkspaceMember : "contains"
    Workspace ||--o{ Bounty : "manages"
    
    User ||--o{ Bounty : "assigns"
    Bounty ||--o{ Transaction : "generates"
    
    User {
        Guid Id PK
        string Email
        string Username
        UserRole Role
        UserStatus Status
        bool IsFrozen
    }
    
    WalletAccount {
        Guid Id PK
        Guid UserId FK
        Currency Currency
        decimal Balance
    }
    
    Transaction {
        Guid Id PK
        TransactionType Type
        Currency Currency
        decimal Amount
        string Description
        Guid ReferenceGroupId
    }
```

### Multi-Currency System Design

The wallet supports three currencies with automatic account creation:

```
User Registration
       ↓
Automatic Creation of:
┌─────────────────┐  ┌─────────────────┐  ┌─────────────────┐
│   BTC Account   │  │   USD Account   │  │   EUR Account   │
│   Balance: 0.0  │  │   Balance: 0.0  │  │   Balance: 0.0  │
└─────────────────┘  └─────────────────┘  └─────────────────┘
```

### Transaction System Architecture

The system uses a unified transaction model supporting multiple scenarios:

```mermaid
graph LR
    A[Transfer] --> T[Transaction Record]
    B[Conversion] --> T
    C[Bounty Payment] --> T
    D[Admin Top-up] --> T
    
    T --> E[Sender Balance Update]
    T --> F[Recipient Balance Update]
    T --> G[Audit Trail]
    T --> H[Payment History]
```

**Transaction Types**:
- **Transfer**: P2P money transfers between users
- **Conversion**: Currency exchange within user's accounts
- **BountyFunding**: Workspace bounty creation payments
- **BountyRelease**: Bounty completion payouts
- **AdminCredit**: Administrative balance top-ups

---

## Service Architecture

### Service Layer Organization

```mermaid
graph TD
    A[Controllers] --> B[Application Services]
    B --> C[Domain Services]
    B --> D[Infrastructure Services]
    
    subgraph "Application Services"
        B1[AuthService]
        B2[WalletService]
        B3[PaymentService]
        B4[ConversionService]
        B5[AdminService]
        B6[DashboardService]
    end
    
    subgraph "Infrastructure Services"
        D1[CoinGeckoService]
        D2[JwtService]
        D3[BackgroundServices]
    end
    
    B1 --> B2
    B3 --> B2
    B4 --> D1
    B5 --> B2
    B6 --> B1
    B6 --> B2
    B6 --> B3
```

### Key Service Responsibilities

| Service | Core Responsibility | Key Operations |
|---------|-------------------|----------------|
| **AuthService** | User authentication & management | Register, Login, Google OAuth, Profile |
| **WalletService** | Account creation & balance management | Create accounts, Check balances, Update balances |
| **PaymentService** | Money transfers & transaction history | Send money, Payment history, User search |
| **ConversionService** | Currency exchange operations | Currency conversion, Exchange rates |
| **DashboardService** | Data aggregation for UI | Balances, Recent transactions, Price data |
| **AdminService** | Administrative operations | User management, Account freezing, Fund top-ups |
| **CoinGeckoService** | External price data | Real-time prices, Historical data, Exchange rates |

### Background Service Architecture

```mermaid
graph LR
    A[InactiveAccountMonitorService] --> B[Periodic Account Check]
    B --> C[User Activity Analysis]
    C --> D[Auto-freeze Inactive Accounts]
    D --> E[Audit Log Creation]
    
    F[PriceUpdateService] --> G[CoinGecko API Call]
    G --> H[Rate Limit Management]
    H --> I[Database Price Update]
    I --> J[Cache Refresh]
```

---

## Data Flow Patterns

### 1. User Registration Flow

```mermaid
sequenceDiagram
    participant Client
    participant AuthController
    participant AuthService
    participant WalletService
    participant Database
    
    Client->>AuthController: POST /api/auth/register
    AuthController->>AuthController: Validate Input
    AuthController->>AuthService: RegisterAsync(request)
    AuthService->>Database: Create User
    AuthService->>WalletService: CreateWalletAccountsAsync(userId)
    WalletService->>Database: Create BTC/USD/EUR Accounts
    AuthService->>AuthService: Generate JWT Token
    AuthService->>AuthController: Return AuthResponse
    AuthController->>Client: Return Success + Token
```

### 2. Currency Conversion Flow

```mermaid
sequenceDiagram
    participant Client
    participant ConversionController
    participant ConversionService
    participant CoinGeckoService
    participant Database
    
    Client->>ConversionController: POST /api/conversions
    ConversionController->>ConversionService: ConvertAsync(request)
    ConversionService->>CoinGeckoService: GetExchangeRateAsync()
    CoinGeckoService->>CoinGeckoService: Check Cache
    ConversionService->>Database: Begin Transaction
    ConversionService->>Database: Debit Source Account
    ConversionService->>Database: Credit Target Account
    ConversionService->>Database: Create Transaction Records
    ConversionService->>Database: Commit Transaction
    ConversionService->>ConversionController: Return Result
    ConversionController->>Client: Return Success
```

### 3. Dashboard Data Aggregation

```mermaid
graph TD
    A[Dashboard Request] --> B[DashboardService]
    B --> C[WalletService: Get Balances]
    B --> D[CoinGeckoService: Get Rates]
    B --> E[PaymentService: Recent Transactions]
    B --> F[PriceService: Price History]
    
    C --> G[Data Aggregation]
    D --> G
    E --> G
    F --> G
    
    G --> H[DTO Mapping]
    H --> I[Dashboard Response]
```

---

## External Integrations

### 1. CoinGecko API Integration

**Purpose**: Real-time cryptocurrency prices and exchange rates

```mermaid
graph LR
    A[CoinGeckoService] --> B[HTTP Client]
    B --> C[CoinGecko API]
    B --> D[Response Cache]
    B --> E[Fallback Data]
    
    D --> F[2-minute TTL]
    E --> G[Realistic Mock Rates]
    
    C --> H[Live Market Data]
    G --> I[Development/Offline Mode]
    H --> J[Production Data]
```

**Features**:
- **Smart Caching**: 2-minute in-memory cache to respect rate limits
- **Fallback System**: Realistic mock data when API unavailable
- **Multiple Endpoints**: Current prices, historical data, exchange rates
- **Configurable Plans**: Support for demo and pro API tiers

### 2. Google OAuth Integration

**Purpose**: Third-party authentication via Firebase ID tokens

```csharp
// Secure JWT validation implementation
public async Task<AuthResponse> GoogleLoginAsync(GoogleLoginRequest request) 
{
    // Production: Validate JWT signature and claims
    var payload = await GoogleJsonWebSignature.ValidateAsync(
        request.IdToken, 
        new ValidationSettings { 
            Audience = new[] { _googleOAuthOptions.ClientId } 
        });
    
    // Development: Graceful fallback for testing
    if (payload == null && IsDevEnvironment) 
    {
        payload = CreateTestPayload();
    }
    
    // User creation or login logic
    return await ProcessGoogleUser(payload);
}
```

### 3. PostgreSQL Database Architecture

**Schema Design**:
- **Users**: Authentication and role management
- **WalletAccounts**: Multi-currency balance tracking
- **Transactions**: Comprehensive transaction logging
- **Workspaces & Bounties**: Collaboration features
- **ExchangeRates & PriceHistory**: Market data storage
- **AdminActions**: Audit trail for administrative operations

**Performance Optimizations**:
- Strategic indexing on frequently queried columns
- Efficient foreign key relationships
- Migration-based schema evolution
- Connection pooling and timeout management

---

## Security & Configuration

### Authentication Architecture

```mermaid
graph TD
    A[Client Request] --> B{Has JWT Token?}
    B -->|No| C[Anonymous Endpoints Only]
    B -->|Yes| D[JWT Middleware]
    D --> E[Token Validation]
    E --> F{Valid Token?}
    F -->|No| G[401 Unauthorized]
    F -->|Yes| H[Extract Claims]
    H --> I[Set User Context]
    I --> J[Controller Action]
    
    K[Google OAuth] --> L[Firebase ID Token]
    L --> M[Backend Validation]
    M --> N[User Creation/Login]
    N --> O[JWT Token Generation]
```

### Security Features

| Feature | Implementation | Purpose |
|---------|---------------|---------|
| **Password Security** | BCrypt hashing | Industry-standard password protection |
| **JWT Authentication** | RS256 signatures | Stateless, secure token system |
| **Google OAuth** | Firebase ID token validation | Third-party authentication |
| **Role-based Access** | Admin vs User permissions | Granular access control |
| **Account Freezing** | Status-based restrictions | Administrative security controls |
| **Audit Logging** | Comprehensive action tracking | Security and compliance monitoring |

### Configuration Management

```mermaid
graph LR
    A[Environment Variables] --> B[Configuration Hierarchy]
    C[.env Files] --> B
    D[appsettings.json] --> B
    E[appsettings.Development.json] --> B
    
    B --> F[Application Configuration]
    F --> G[Database Connections]
    F --> H[JWT Settings]
    F --> I[External API Keys]
    F --> J[CORS Origins]
```

**Configuration Layers**:
1. **Environment Variables**: Production secrets and deployment settings
2. **.env Files**: Development convenience and local testing
3. **appsettings.json**: Default configuration values
4. **Development Overrides**: Local development customizations

---

## Deployment Architecture

### Production Stack

```mermaid
graph TB
    A[Client Applications] --> B[Load Balancer]
    B --> C[Railway App Instance]
    C --> D[ASP.NET Core API]
    D --> E[PostgreSQL Database]
    
    C --> F[External APIs]
    F --> G[CoinGecko API]
    F --> H[Google OAuth]
    
    I[GitHub Repository] --> J[Railway Auto-Deploy]
    J --> C
    
    K[Vercel Frontend] --> A
```

### Deployment Configuration

**Railway Backend**:
- **Docker Container**: Multi-stage build with .NET 10.0 runtime
- **Health Checks**: `/health` endpoint monitoring
- **Auto-deployment**: GitHub integration for continuous deployment
- **Environment Secrets**: Secure credential management
- **Database**: Managed PostgreSQL with connection pooling

**Environment Variables**:
```bash
# Database Configuration
POSTGRES_HOST=postgres.railway.internal
POSTGRES_PORT=5432
POSTGRES_DB=railway
POSTGRES_USER=postgres
POSTGRES_PASSWORD=***

# JWT Configuration  
JWT_SECRET_KEY=***
JWT_ISSUER=StaxsWallet
JWT_AUDIENCE=StaxsWalletUsers

# External API Keys
COINGECKO_API_KEY=***
GOOGLE_CLIENT_ID=***
```

### CI/CD Pipeline

```mermaid
graph LR
    A[Git Push] --> B[GitHub Actions]
    B --> C[Run Tests]
    C --> D[Build Application]
    D --> E[Deploy to Railway]
    E --> F[Health Check]
    F --> G[Deployment Success]
    
    C --> H{Tests Failed?}
    H -->|Yes| I[Deployment Blocked]
    H -->|No| D
```

---

## Summary

The Staxs Wallet backend architecture provides a robust, scalable foundation for multi-currency digital wallet operations. The clean architecture ensures maintainability and testability, while comprehensive security measures protect user funds and data. External integrations provide real-time market data and flexible authentication options, making the system both powerful and user-friendly.

**Key Strengths**:
- ✅ **Clean Architecture**: Clear separation of concerns and testability
- ✅ **Multi-Currency Support**: Native BTC/USD/EUR handling
- ✅ **Comprehensive Security**: JWT, OAuth, role-based access, audit trails
- ✅ **External Integrations**: Real-time market data and third-party auth
- ✅ **Production Ready**: Full CI/CD, monitoring, and deployment automation
- ✅ **Extensive Testing**: 172 tests covering all major functionality

This architecture supports both current requirements and future growth while maintaining high standards for security, performance, and developer experience.