# Backend Architecture

The Staxs Wallet backend follows Clean Architecture principles with a four-layer design that ensures maintainability, testability, and clear separation of concerns.

## Architecture Overview

```
┌─────────────────────────────────────────┐
│           API Layer                     │
│     Controllers & Middleware            │
└─────────────────┬───────────────────────┘
                  │
┌─────────────────▼───────────────────────┐
│        Application Layer                │
│    Service Interfaces & DTOs            │
└─────────────────┬───────────────────────┘
                  │
┌─────────────────▼───────────────────────┐
│      Infrastructure Layer              │
│  Database Access & External APIs       │
└─────────────────┬───────────────────────┘
                  │
┌─────────────────▼───────────────────────┐
│         Domain Layer                    │
│    Core Business Entities & Rules      │
└─────────────────────────────────────────┘
```

## Layer Responsibilities

### API Layer
- **HTTP Controllers** - Handle requests and responses
- **Middleware** - Authentication, error handling, CORS
- **Configuration** - Dependency injection, database setup
- **Validation** - Input validation with FluentValidation

### Application Layer  
- **Service Interfaces** - Define business capabilities
- **DTOs** - Data transfer objects for API contracts
- **Use Cases** - Application-specific business logic

### Infrastructure Layer
- **Concrete Services** - Implement application interfaces
- **Database Access** - Entity Framework Core with PostgreSQL
- **External APIs** - CoinGecko integration, Google OAuth
- **Background Services** - Automated monitoring and data sync

### Domain Layer
- **Entities** - Core business objects (User, WalletAccount, Transaction)
- **Enums** - Type-safe constants (Currency, TransactionType, UserRole)
- **Business Rules** - Domain logic and constraints

## Core Services

### Authentication Service
- User registration and login
- JWT token generation and validation
- Google OAuth integration
- Password hashing with BCrypt

### Wallet Service
- Multi-currency account creation (BTC/USD/EUR)
- Balance management and tracking
- Account status control (active, frozen, banned)

### Payment Service  
- Peer-to-peer money transfers
- Transaction history and tracking
- User search and discovery
- Atomic transaction processing

### Conversion Service
- Real-time currency exchange
- Live exchange rate integration
- Multi-step transaction linking

### Admin Service
- User management (freeze, ban, unban)
- Account fund top-ups
- Administrative action audit trails

## Data Architecture

### Multi-Currency Model
Each user automatically receives three wallet accounts:
- **Bitcoin (BTC)** - Cryptocurrency wallet
- **US Dollar (USD)** - Fiat currency account  
- **Euro (EUR)** - Alternative fiat currency

### Transaction System
All balance changes are recorded as transactions with:
- **Type** - Transfer, conversion, bounty payment, admin action
- **Status** - Pending, completed, failed
- **Audit Trail** - Complete history for compliance
- **Reference Grouping** - Links related transactions (e.g., conversions)

## External Integrations

### CoinGecko API
- Real-time Bitcoin prices in USD and EUR
- Historical price data for charts
- Exchange rates for currency conversion
- Smart caching to respect rate limits

### Google OAuth
- Third-party authentication via Firebase ID tokens
- Secure token validation with Google.Apis.Auth library
- Automatic user creation for new Google accounts

### PostgreSQL Database
- ACID-compliant transaction processing
- Optimized indexing for financial queries
- Migration-based schema evolution
- Connection pooling for performance

## Security Architecture

### Authentication Flow
1. User provides credentials (email/password or Google OAuth)
2. Backend validates credentials and account status
3. JWT token generated with user claims and expiration
4. Client includes token in Authorization header for API requests
5. Middleware validates token signature and extracts user context

### Authorization Levels
- **Anonymous** - Registration and login only
- **User** - Full wallet operations (send, receive, convert)
- **Admin** - User management and system administration

### Account Security
- **Password Protection** - BCrypt hashing with salt
- **Token Security** - JWT with configurable expiration
- **Account States** - Active, frozen (receive-only), or banned
- **Audit Logging** - All financial and administrative actions tracked

## Development Standards

### Code Quality
- **Dependency Injection** - All services registered in DI container
- **Interface Segregation** - Clean contracts between layers
- **Error Handling** - Structured exceptions with proper HTTP status codes
- **Input Validation** - FluentValidation for all API inputs

### Testing Strategy
- **172 Automated Tests** - Comprehensive coverage across all layers
- **Unit Tests** - Service logic and business rules
- **Integration Tests** - Database operations and external APIs
- **Controller Tests** - HTTP endpoint validation

### Database Management
- **Code-First Migrations** - Schema changes tracked in version control
- **Seed Data** - Automated setup of demo users and initial data
- **Performance Optimization** - Strategic indexing and query optimization

The architecture provides a solid foundation for secure, scalable multi-currency wallet operations while maintaining clean separation of concerns and comprehensive testing coverage.