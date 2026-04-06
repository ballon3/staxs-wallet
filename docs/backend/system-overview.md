# Staxs Wallet Backend System Overview

*A high-level system map for stakeholders, designers, and new developers*

## System Purpose

Staxs Wallet is a **multi-currency digital wallet and treasury management system** designed for collaborative teams and workspaces. It provides secure Bitcoin (BTC), US Dollar (USD), and Euro (EUR) account management with peer-to-peer transfers, currency conversion, and bounty-based reward systems.

## Core User Flows

### 1. User Onboarding
```
Registration → Email/Google Auth → Auto-create BTC/USD/EUR Accounts → Dashboard
```

### 2. Wallet Operations  
```
Send Money → User Search → Amount/Currency → Transfer → Transaction History
Currency Convert → Exchange Rate → Conversion → Updated Balances
```

### 3. Workspace Collaboration
```
Create Workspace → Invite Members → Create Bounties → Fund Bounties → Release Payments
```

### 4. Administrative Management
```
Admin Panel → User Management → Account Freezing → Balance Top-ups → Audit Logs
```

---

## System Architecture Map

```
┌─────────────────────────────────────────────────────────────────────────────┐
│                           CLIENT APPLICATIONS                               │
├─────────────────┬─────────────────┬─────────────────┬─────────────────────┤
│   Web Frontend   │   Mobile App     │   Admin Panel    │   Future Clients    │
│   (React/Vite)   │   (Future)       │   (React)        │   (API First)       │
└─────────────────┴─────────────────┴─────────────────┴─────────────────────┘
                                    │
                              ┌─────▼─────┐
                              │   HTTPS   │
                              │  Gateway  │
                              └─────┬─────┘
                                    │
┌─────────────────────────────────────────────────────────────────────────────┐
│                       STAXS WALLET BACKEND API                              │
│                        (ASP.NET Core 10.0)                                 │
├─────────────────────────────────────────────────────────────────────────────┤
│                                                                             │
│  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐      │
│  │    Auth     │  │   Wallet    │  │  Payments   │  │    Admin    │      │
│  │ Controller  │  │ Controller  │  │ Controller  │  │ Controller  │      │
│  └─────────────┘  └─────────────┘  └─────────────┘  └─────────────┘      │
│                                                                             │
│  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐      │
│  │    Auth     │  │   Wallet    │  │   Payment   │  │    Admin    │      │
│  │   Service   │  │   Service   │  │   Service   │  │   Service   │      │
│  └─────────────┘  └─────────────┘  └─────────────┘  └─────────────┘      │
│                                                                             │
│                    ┌─────────────────────────────────┐                    │
│                    │      Entity Framework Core      │                    │
│                    │       (Database Access)        │                    │
│                    └─────────────────────────────────┘                    │
│                                                                             │
└─────────────────────────────┬───────────────────────────────────────────────┘
                              │
                ┌─────────────▼─────────────┐
                │      PostgreSQL Database   │
                │                            │
                │  • Users & Authentication  │
                │  • Wallet Accounts         │
                │  • Transactions           │
                │  • Workspaces & Bounties  │
                │  • Exchange Rates         │
                │  • Audit Logs             │
                └────────────────────────────┘
```

### External Service Integration

```
┌─────────────────┐    ┌─────────────────┐    ┌─────────────────┐
│   CoinGecko API │    │  Google OAuth   │    │ Railway Platform│
│                 │    │                 │    │                 │
│ • BTC Prices    │◄───┤                 │◄───┤ • Deployment    │
│ • Exchange Rates│    │ • ID Tokens     │    │ • Database      │  
│ • Market Data   │    │ • User Profiles │    │ • Monitoring    │
└─────────────────┘    └─────────────────┘    └─────────────────┘
```

---

## Data Architecture

### Core Entity Relationships

```mermaid
erDiagram
    USER ||--o{ WALLET_ACCOUNT : "owns"
    USER ||--o{ TRANSACTION : "initiates"
    USER ||--o{ WORKSPACE_MEMBER : "participates"
    
    WALLET_ACCOUNT {
        uuid id PK
        uuid user_id FK
        enum currency "BTC|USD|EUR"
        decimal balance
        datetime created_at
    }
    
    TRANSACTION {
        uuid id PK
        enum type "Transfer|Conversion|Bounty"
        uuid from_account FK
        uuid to_account FK
        decimal amount
        enum status "Pending|Completed|Failed"
        uuid reference_group_id
    }
    
    WORKSPACE {
        uuid id PK
        string name
        datetime created_at
    }
    
    BOUNTY {
        uuid id PK
        uuid workspace_id FK
        string title
        decimal reward_amount
        enum currency
        enum status "Open|Funded|Paid"
    }
```

### Multi-Currency Account Structure

```
User: john@example.com
├── BTC Account
│   ├── Balance: 0.025 BTC
│   └── Transactions: [Send, Receive, Convert]
├── USD Account  
│   ├── Balance: $1,240.50
│   └── Transactions: [Send, Receive, Convert, Bounty]
└── EUR Account
    ├── Balance: €320.00
    └── Transactions: [Send, Receive, Convert]
```

---

## API Structure

### Authentication Endpoints
```
POST /api/auth/register     → Create new user account
POST /api/auth/login        → Email/password authentication  
POST /api/auth/google       → Google OAuth authentication
GET  /api/auth/me          → Get current user profile
```

### Wallet Management Endpoints
```
GET  /api/dashboard         → User balances, rates, transactions
GET  /api/users/search      → Find users for transfers
```

### Payment & Transfer Endpoints
```
POST /api/payments/send     → Transfer money between users
GET  /api/payments/history  → Transaction history
POST /api/conversions       → Convert between currencies
GET  /api/conversions/rate  → Get current exchange rates
```

### Market Data Endpoints
```
GET  /api/prices/current    → Current BTC prices (USD/EUR)
GET  /api/prices/history    → Historical price charts
```

### Administrative Endpoints
```
POST /api/admin/topups      → Credit user accounts (admin only)
POST /api/admin/users/{id}/freeze   → Freeze user account
POST /api/admin/users/{id}/ban      → Ban user account
GET  /api/admin/users       → List all users (admin only)
```

---

## Security Architecture

### Authentication Flow
```
1. User Login → Email/Password or Google OAuth
2. Backend Validation → User verification, account status check
3. JWT Token Generation → Signed token with user claims
4. Client Storage → Token stored in localStorage
5. API Requests → Bearer token in Authorization header
6. Token Validation → Signature verification, expiration check
7. User Context → Claims extraction for authorization
```

### Authorization Levels
```
┌─────────────────┐  ┌─────────────────┐  ┌─────────────────┐
│  Anonymous       │  │  Authenticated   │  │  Admin          │
│                  │  │      User        │  │                 │
├─────────────────┤  ├─────────────────┤  ├─────────────────┤
│ • Register       │  │ • Dashboard      │  │ • User Management│
│ • Login          │  │ • Send Money     │  │ • Account Freeze │
│ • Health Check   │  │ • Convert Currency│ │ • Balance Top-up │
│                  │  │ • View History   │  │ • Audit Logs    │
│                  │  │ • Workspace      │  │ • System Config │
└─────────────────┘  └─────────────────┘  └─────────────────┘
```

### Account Security States
```
Active User → Can perform all operations
Frozen User → Can receive but not send money
Banned User → Cannot login, all operations blocked
```

---

## External Dependencies

### CoinGecko Integration
**Purpose**: Real-time cryptocurrency market data

```
API Calls:
├── Current Prices → /simple/price?ids=bitcoin&vs_currencies=usd,eur
├── Exchange Rates → /exchange_rates  
└── Price History → /coins/bitcoin/market_chart?days=7

Features:
├── 2-minute caching to respect rate limits
├── Fallback data when API unavailable
└── Support for demo and pro API tiers
```

### Google OAuth Integration  
**Purpose**: Third-party authentication via Firebase

```
Flow:
1. Frontend → Firebase SDK authentication
2. Client → Receives Firebase ID token
3. Backend → Validates token with Google
4. System → Creates or logs in user
5. Response → Returns JWT for API access
```

### Database Infrastructure
**Purpose**: Persistent data storage

```
PostgreSQL Features:
├── ACID compliance for financial transactions
├── Advanced indexing for performance
├── Migration-based schema evolution
├── Connection pooling and optimization
└── Automated backups and replication
```

---

## Deployment Architecture

### Production Environment

```
┌─────────────────┐    ┌─────────────────┐    ┌─────────────────┐
│   Vercel CDN    │    │ Railway Platform│    │  PostgreSQL DB  │
│                 │    │                 │    │                 │
│ • Frontend      │    │ • Backend API   │◄───┤ • User Data     │
│ • Static Assets │    │ • Docker Image  │    │ • Transactions  │
│ • Global Edge   │    │ • Auto-scaling  │    │ • Market Data   │
└─────────────────┘    └─────────────────┘    └─────────────────┘
         │                       │                       │
         └───────────────────────┼───────────────────────┘
                                 │
                    ┌─────────────▼─────────────┐
                    │      GitHub Actions       │
                    │                           │
                    │ • Automated Testing       │
                    │ • Build & Deploy          │
                    │ • Environment Management  │
                    └───────────────────────────┘
```

### Environment Configuration

| Environment | Frontend | Backend | Database |
|-------------|----------|---------|----------|
| **Development** | Local (Vite) | Local (.NET) | Local PostgreSQL |
| **Staging** | Vercel Preview | Railway Staging | Railway PostgreSQL |
| **Production** | Vercel Production | Railway Production | Railway PostgreSQL |

---

## Monitoring & Operations

### Health Monitoring
```
Application Health:
├── /health endpoint → Basic application status  
├── Database connectivity → PostgreSQL connection test
├── External API status → CoinGecko availability check
└── Background services → Monitoring service health
```

### Business Metrics
```
Financial Operations:
├── Daily transaction volume and values
├── Currency conversion frequency
├── Failed payment rates
├── User balance distributions
└── Workspace and bounty activity
```

### Technical Metrics
```
Performance Monitoring:
├── API response times (target: <500ms)
├── Database query performance
├── External API latency
├── Memory and CPU usage
└── Error rates and exception tracking
```

---

## Development Workflow

### Local Development Setup
```bash
# 1. Clone repository
git clone https://github.com/your-org/staxs-wallet.git

# 2. Setup backend
cd apps/api/Staxs.Wallet.Api
cp .env.example .env
dotnet restore
dotnet ef database update

# 3. Start services
dotnet run # Backend API on :5200
cd ../../../apps/web && npm run dev # Frontend on :5174
```

### Testing Strategy
```
Test Levels:
├── Unit Tests (147 tests) → Service logic, validation rules
├── Integration Tests (25 tests) → Database interactions, API flows  
├── Controller Tests (14 tests) → HTTP endpoint validation
└── End-to-End Tests (Future) → Complete user journey testing
```

### Deployment Process
```
1. Feature Development → Local development branch
2. Pull Request → Code review and automated testing
3. Merge to main → Triggers CI/CD pipeline
4. Automated Tests → All 172 tests must pass
5. Build & Deploy → Railway (backend) + Vercel (frontend)
6. Health Checks → Automated verification of deployment
7. Monitoring → Post-deployment observation period
```

---

## Future Roadmap

### Phase 4: Enhanced Features
- [ ] Two-factor authentication (2FA)
- [ ] Advanced reporting and analytics  
- [ ] Webhook system for external integrations
- [ ] Mobile app development
- [ ] Additional cryptocurrency support

### Phase 5: Scale & Performance
- [ ] Database sharding and optimization
- [ ] Caching layer (Redis) implementation
- [ ] Message queue system for background processing
- [ ] Advanced monitoring and alerting
- [ ] Load balancing and auto-scaling

### Phase 6: Enterprise Features
- [ ] White-label solution capabilities
- [ ] Advanced permission system
- [ ] Compliance reporting tools
- [ ] Enterprise SSO integration
- [ ] Advanced audit and compliance features

---

## Support & Documentation

### Developer Resources
- 📚 **API Documentation**: Available at `/swagger` endpoint
- 🏗️ **Architecture Guide**: Detailed technical documentation
- 🔧 **Maintenance Guide**: Operations and troubleshooting
- 🧪 **Testing Guide**: Test suite and quality assurance

### Getting Help
- 🐛 **Bug Reports**: GitHub issues with detailed reproduction steps
- 💡 **Feature Requests**: GitHub discussions for new capabilities  
- 📞 **Technical Support**: Internal development team contact
- 📖 **Documentation**: Comprehensive guides and API references

This system overview provides a foundation for understanding the Staxs Wallet backend architecture, capabilities, and operational requirements. For detailed technical implementation, refer to the Architecture Guide and Maintenance Guide.