# Staxs Wallet Backend

*A production-ready multi-currency digital wallet API*

## What's Built

Staxs Wallet provides a complete backend API for managing Bitcoin (BTC), US Dollars (USD), and Euros (EUR) across user accounts and collaborative workspaces.

### 🏦 **Core Features**
- **Multi-Currency Wallets** - Automatic BTC/USD/EUR account creation
- **Secure Authentication** - JWT tokens + Google OAuth integration  
- **Peer-to-Peer Transfers** - Send money between users
- **Currency Conversion** - Real-time exchange with live market rates
- **Administrative Controls** - User management, account freezing, fund top-ups
- **Workspace Collaboration** - Team bounties and shared treasury management

### 🔐 **Security & Compliance**
- **Production Authentication** - BCrypt password hashing, JWT tokens
- **Role-based Authorization** - Admin and user permission levels
- **Account Security** - Freeze, ban, and audit capabilities
- **Transaction Integrity** - ACID-compliant financial operations
- **Comprehensive Audit Trail** - Complete logging of all financial actions

### 🌐 **Live Integrations**
- **CoinGecko API** - Real-time Bitcoin prices and exchange rates
- **Google OAuth** - Third-party authentication via Firebase
- **PostgreSQL Database** - Production-grade data persistence
- **Railway Deployment** - Cloud hosting with auto-scaling

---

## API Capabilities

### Authentication & Users
```
POST /api/auth/register     → Create user account with automatic wallet setup
POST /api/auth/login        → Email/password authentication  
POST /api/auth/google       → Google OAuth sign-in
GET  /api/auth/me          → User profile information
```

### Wallet Operations
```
GET  /api/dashboard         → Account balances, rates, recent transactions
GET  /api/users/search      → Find users for money transfers
```

### Payments & Transfers
```
POST /api/payments/send     → Send money to other users
GET  /api/payments/history  → Complete transaction history
POST /api/conversions       → Convert between BTC/USD/EUR
GET  /api/conversions/rate  → Current exchange rates
```

### Market Data
```
GET  /api/prices/current    → Live Bitcoin prices in USD/EUR
GET  /api/prices/history    → Historical price data for charts
```

### Administration (Admin Only)
```
POST /api/admin/topups            → Add funds to user accounts
POST /api/admin/users/{id}/freeze → Freeze user transactions
POST /api/admin/users/{id}/ban    → Ban user access
GET  /api/admin/users            → User management interface
```

---

## Technical Architecture

### Clean Architecture Design
```
API Layer (Controllers & Middleware)
    ↓
Application Layer (Business Logic Interfaces)
    ↓  
Infrastructure Layer (Database & External Services)
    ↓
Domain Layer (Core Business Entities)
```

### Technology Stack
- **ASP.NET Core 10.0** - Modern web API framework
- **Entity Framework Core** - Database ORM with PostgreSQL
- **JWT Authentication** - Stateless token-based security
- **Google.Apis.Auth** - Secure OAuth token validation
- **FluentValidation** - Comprehensive input validation
- **xUnit Testing** - 172 automated tests covering all functionality

### Production Infrastructure
- **Railway Cloud Platform** - Auto-scaling backend deployment
- **PostgreSQL Database** - Managed database with automated backups
- **Docker Containers** - Consistent deployment environments
- **GitHub Actions CI/CD** - Automated testing and deployment
- **Health Monitoring** - Application and database health checks

---

## Data Model

### Multi-Currency Account Structure
```
User Account
├── Bitcoin (BTC) Wallet
├── US Dollar (USD) Wallet  
└── Euro (EUR) Wallet
```

### Transaction Types
- **Transfer** - Peer-to-peer money transfers
- **Conversion** - Currency exchange operations
- **BountyFunding** - Workspace bounty creation payments
- **BountyRelease** - Task completion payouts  
- **AdminCredit** - Administrative fund additions

### Security States
- **Active** - Full account access and operations
- **Frozen** - Can receive funds but cannot send
- **Banned** - Complete account access restriction

---

## Development & Testing

### Test Coverage
- **172 Comprehensive Tests** covering all major functionality
- **Unit Tests** - Service logic and business rules
- **Integration Tests** - Database operations and API flows
- **Controller Tests** - HTTP endpoint validation
- **Security Tests** - Authentication and authorization

### Code Quality Standards
- **Clean Architecture** patterns throughout
- **SOLID Principles** implementation
- **Dependency Injection** for all services
- **Input Validation** with FluentValidation
- **Error Handling** with structured responses

### Development Workflow
```
Feature Development → Pull Request → Automated Tests → Code Review → Merge → Auto-Deploy
```

---

## Getting Started

### API Documentation
- **Swagger UI** - Available at `/swagger` when running the API
- **Live API** - Production documentation at `https://api.wallet.staxs.dev/swagger`

### Authentication
All endpoints (except registration/login) require JWT authentication:
```bash
Authorization: Bearer <your-jwt-token>
```

### Example Usage
```bash
# Register new user
curl -X POST https://api.wallet.staxs.dev/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"email":"user@example.com","username":"user","password":"SecurePass123!"}'

# Get dashboard data
curl -X GET https://api.wallet.staxs.dev/api/dashboard \
  -H "Authorization: Bearer <jwt-token>"

# Send money
curl -X POST https://api.wallet.staxs.dev/api/payments/send \
  -H "Authorization: Bearer <jwt-token>" \
  -H "Content-Type: application/json" \
  -d '{"recipientUserId":"uuid","currency":"USD","amount":50.0,"description":"Payment"}'
```

---

## Production Status

### ✅ **Fully Operational**
- Complete user registration and authentication system
- Multi-currency wallet management (BTC/USD/EUR)
- Peer-to-peer money transfers with transaction history
- Real-time currency conversion with live market rates
- Administrative user management and security controls
- Comprehensive audit logging and compliance features

### 🔒 **Enterprise Security**
- Production-grade authentication and authorization
- Encrypted password storage and secure token handling
- Account freeze/ban capabilities for security management
- Complete transaction audit trails for compliance
- HTTPS enforcement and secure API communication

### 📊 **Monitoring & Reliability**
- Application health checks and monitoring
- Database performance optimization
- External API integration with fallback systems
- Automated deployment with zero-downtime updates
- Comprehensive error logging and alerting

The Staxs Wallet backend is a production-ready system powering secure multi-currency digital wallet operations with enterprise-grade security and reliability.