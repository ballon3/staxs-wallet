# Staxs Wallet Backend: What You Maintain vs. What's Generated

*A practical guide for developers and DevOps teams on maintenance responsibilities*

## Quick Reference

### 🔧 **What You Maintain** (Manual Updates Required)
- Business Logic & Services
- Entity Models & Relationships  
- API Endpoints & Controllers
- Configuration & Environment Variables
- External API Integrations
- Security Policies & Authentication
- Custom Middleware & Validation Rules
- Deployment Scripts & Docker Configuration

### 🤖 **What's Generated** (Automated or Framework-Managed)
- Entity Framework Migrations
- Swagger/OpenAPI Documentation  
- JWT Token Generation/Validation
- Dependency Injection Container
- Database Connection Management
- HTTP Request/Response Serialization
- CORS Policy Enforcement
- Health Check Endpoints

---

## Detailed Breakdown

## 🔧 Manual Maintenance Areas

### 1. Business Logic & Core Services

**What You Maintain:**
```
/Infrastructure/Services/
├── AuthService.cs           ⚡ Authentication logic, Google OAuth integration
├── WalletService.cs         ⚡ Balance management, account creation  
├── PaymentService.cs        ⚡ Money transfers, transaction processing
├── ConversionService.cs     ⚡ Currency exchange logic
├── AdminService.cs          ⚡ User management, account freezing
├── DashboardService.cs      ⚡ Data aggregation for UI
└── CoinGeckoService.cs      ⚡ External API integration, caching logic
```

**Maintenance Tasks:**
- 🔄 Update business rules when requirements change
- 🔄 Modify transaction processing logic
- 🔄 Adjust external API integration parameters
- 🔄 Update validation rules and error handling
- 🔄 Performance optimization and caching strategies

**Example Maintenance Scenario:**
```csharp
// When adding support for a new currency (e.g., GBP)
public enum Currency 
{
    BTC,
    USD,
    EUR,
    GBP  // ← Manual addition required
}

// Update wallet service to handle new currency
public async Task CreateWalletAccountsAsync(Guid userId) 
{
    var currencies = new[] { Currency.BTC, Currency.USD, Currency.EUR, Currency.GBP };
    // ↑ Manual update required
}
```

### 2. Entity Models & Database Schema

**What You Maintain:**
```
/Domain/Entities/
├── User.cs                  ⚡ User properties, relationships, business rules
├── WalletAccount.cs         ⚡ Account structure, balance tracking
├── Transaction.cs           ⚡ Transaction properties, status tracking
├── Workspace.cs             ⚡ Collaboration features
├── Bounty.cs               ⚡ Reward system properties
└── ExchangeRate.cs         ⚡ Currency conversion data
```

**Maintenance Tasks:**
- 🔄 Add new entity properties when features expand
- 🔄 Update relationships between entities
- 🔄 Modify constraints and validation attributes
- 🔄 Create new entities for additional features

**Example Maintenance Scenario:**
```csharp
// Adding two-factor authentication support
public class User 
{
    // Existing properties...
    public bool TwoFactorEnabled { get; set; }        // ← Manual addition
    public string? TwoFactorSecret { get; set; }      // ← Manual addition
    public DateTime? LastTwoFactorVerification { get; set; }  // ← Manual addition
}
```

### 3. API Controllers & Endpoints

**What You Maintain:**
```
/Api/Controllers/
├── AuthController.cs        ⚡ Authentication endpoints, input validation
├── DashboardController.cs   ⚡ Dashboard data endpoints
├── PaymentsController.cs    ⚡ Payment transfer endpoints
├── ConversionsController.cs ⚡ Currency conversion endpoints
├── AdminController.cs       ⚡ Administrative endpoints
├── PricesController.cs      ⚡ Market data endpoints
└── UsersController.cs       ⚡ User management endpoints
```

**Maintenance Tasks:**
- 🔄 Add new endpoints for features
- 🔄 Update request/response models
- 🔄 Modify authorization requirements
- 🔄 Update input validation rules
- 🔄 Handle new HTTP status codes

**Example Maintenance Scenario:**
```csharp
// Adding support for transaction filtering
[HttpGet("history")]
public async Task<ActionResult<List<TransactionDto>>> GetPaymentHistory(
    [FromQuery] DateTime? fromDate,     // ← Manual addition
    [FromQuery] DateTime? toDate,       // ← Manual addition  
    [FromQuery] Currency? currency,     // ← Manual addition
    [FromQuery] TransactionType? type)  // ← Manual addition
{
    // Update service call with new parameters
}
```

### 4. Configuration & Environment Management

**What You Maintain:**
```
/Api/
├── appsettings.json         ⚡ Default configuration values
├── appsettings.Development.json ⚡ Development overrides
├── .env.example            ⚡ Environment variable templates
├── Program.cs              ⚡ Service registration, middleware setup
└── Dockerfile.railway      ⚡ Docker container configuration
```

**Maintenance Tasks:**
- 🔄 Add new configuration sections for features
- 🔄 Update environment variables for deployment
- 🔄 Modify service registrations in DI container
- 🔄 Update CORS origins for new frontend domains
- 🔄 Adjust logging levels and output formats

**Example Maintenance Scenario:**
```json
// Adding SMS notification service configuration
{
  "GoogleOAuth": { /* existing */ },
  "SmsService": {               // ← Manual addition
    "Provider": "Twilio",
    "AccountSid": "${TWILIO_ACCOUNT_SID}",
    "AuthToken": "${TWILIO_AUTH_TOKEN}",
    "FromNumber": "${TWILIO_FROM_NUMBER}"
  }
}
```

### 5. External API Integrations

**What You Maintain:**
```
/Infrastructure/Services/
├── CoinGeckoService.cs      ⚡ Market data integration, rate limiting
├── AuthService.cs           ⚡ Google OAuth token validation
└── [Future] SmsService.cs   ⚡ Notification services
```

**Maintenance Tasks:**
- 🔄 Update API endpoints when providers change
- 🔄 Modify request/response parsing logic
- 🔄 Adjust rate limiting and caching strategies
- 🔄 Handle API versioning changes
- 🔄 Update authentication methods

**Example Maintenance Scenario:**
```csharp
// Handling CoinGecko API version upgrade
public async Task<decimal> GetExchangeRateAsync(Currency from, Currency to) 
{
    // Old endpoint: /api/v3/simple/price
    // New endpoint: /api/v4/pricing/exchange-rates  ← Manual update required
    var response = await _httpClient.GetAsync($"/api/v4/pricing/exchange-rates?from={from}&to={to}");
}
```

### 6. Background Services & Monitoring

**What You Maintain:**
```
/Infrastructure/Services/
├── InactiveAccountMonitorService.cs  ⚡ Account monitoring logic
├── PriceUpdateService.cs            ⚡ Market data synchronization  
└── [Future] BackupService.cs         ⚡ Data backup automation
```

**Maintenance Tasks:**
- 🔄 Update monitoring thresholds and intervals
- 🔄 Modify automated action logic
- 🔄 Add new background processes
- 🔄 Update error handling and retry policies

---

## 🤖 Framework-Generated Areas

### 1. Entity Framework Migrations

**What's Generated:**
```
/Api/Migrations/
├── 20240101000000_InitialCreate.cs       🤖 Auto-generated
├── 20240115120000_AddGoogleAuth.cs       🤖 Auto-generated
├── 20240201180000_UpdateTransactions.cs  🤖 Auto-generated
└── [Future migrations...]                🤖 Auto-generated
```

**Your Role:**
- ✅ Run migration commands: `dotnet ef migrations add <name>`
- ✅ Review generated migration code before applying
- ✅ Apply migrations: `dotnet ef database update`
- ❌ Don't manually edit migration files

### 2. Swagger/OpenAPI Documentation  

**What's Generated:**
```
Swagger UI at /swagger/index.html
├── API endpoint documentation    🤖 Auto-generated from controllers
├── Request/response schemas      🤖 Auto-generated from DTOs  
├── Authentication requirements   🤖 Auto-generated from attributes
└── Example requests             🤖 Auto-generated from models
```

**Your Role:**
- ✅ Add XML documentation comments to controllers
- ✅ Configure Swagger options in Program.cs
- ❌ Don't manually edit generated documentation

### 3. Dependency Injection Container

**What's Generated:**
```csharp
// Framework automatically handles:
builder.Services.AddScoped<IAuthService, AuthService>();     🤖 Lifetime management
builder.Services.AddDbContext<AppDbContext>(options => {     🤖 Connection pooling
    options.UseNpgsql(connectionString);                     🤖 Context creation
});
```

**Your Role:**
- ✅ Register new services in Program.cs
- ✅ Choose appropriate lifetimes (Scoped, Transient, Singleton)
- ❌ Don't manually manage object lifecycles

### 4. JWT Token Generation/Validation

**What's Generated:**
```csharp
// Framework handles automatically:
var token = new JwtSecurityTokenHandler().WriteToken(jwt);   🤖 Token serialization
ClaimsPrincipal user = context.User;                        🤖 Claims extraction  
bool isAuthenticated = user.Identity.IsAuthenticated;       🤖 Auth validation
```

**Your Role:**
- ✅ Configure JWT options (secret, issuer, audience)
- ✅ Define custom claims for authorization
- ❌ Don't manually parse JWT tokens

### 5. HTTP Request/Response Serialization

**What's Generated:**
```csharp
[HttpPost]
public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request)
{                                                           
    return Ok(response);  // 🤖 Automatic JSON serialization
}
```

**Your Role:**
- ✅ Define DTO classes with proper properties
- ✅ Configure JSON serialization options if needed
- ❌ Don't manually serialize/deserialize JSON

---

## Maintenance Workflows

### 1. Adding a New Feature

```mermaid
graph TD
    A[Feature Request] --> B[Update Domain Entities]
    B --> C[Create/Update DTOs]
    C --> D[Implement Service Logic]
    D --> E[Add Controller Endpoints]
    E --> F[Create EF Migration]
    F --> G[Update Tests]
    G --> H[Deploy to Staging]
    
    style B fill:#ff9999
    style D fill:#ff9999  
    style E fill:#ff9999
    style F fill:#99ff99
    style G fill:#ff9999
    style H fill:#ffff99
```

**Manual Steps**: Red boxes (Domain, Service, Controller)
**Generated Steps**: Green boxes (Migrations)
**Semi-Manual Steps**: Yellow boxes (Deployment)

### 2. External API Changes

```mermaid
graph LR
    A[API Provider Updates] --> B[Update Integration Service]
    B --> C[Modify Request/Response Models]  
    C --> D[Update Configuration]
    D --> E[Test Integration]
    E --> F[Deploy Changes]
    
    style B fill:#ff9999
    style C fill:#ff9999
    style D fill:#ff9999
    style E fill:#ff9999
    style F fill:#ffff99
```

**All Manual Steps** - Framework can't automatically adapt to external changes

### 3. Security Updates

```mermaid
graph TD
    A[Security Advisory] --> B[Update NuGet Packages]
    B --> C[Review Breaking Changes]
    C --> D[Update Authentication Logic]
    D --> E[Update Authorization Policies]  
    E --> F[Run Security Tests]
    F --> G[Deploy Immediately]
    
    style B fill:#99ff99
    style C fill:#ff9999
    style D fill:#ff9999
    style E fill:#ff9999
    style F fill:#ff9999
    style G fill:#ffcc99
```

**Manual Steps**: Security logic updates (Red)
**Framework-Assisted**: Package updates (Green)
**Critical**: Immediate deployment (Orange)

---

## Monitoring & Alerting

### What You Monitor

**Application Health:**
- 🔍 **API Response Times**: Monitor endpoint performance
- 🔍 **Error Rates**: Track 4xx/5xx HTTP responses
- 🔍 **Database Performance**: Query execution times
- 🔍 **External API Status**: CoinGecko, Google OAuth availability
- 🔍 **Background Service Health**: Monitoring service execution

**Business Metrics:**
- 💰 **Transaction Volumes**: Daily/monthly transaction counts
- 💰 **Balance Changes**: Unusual account activity
- 💰 **Failed Transactions**: Payment processing issues
- 👥 **User Activity**: Registration and login rates
- 🔒 **Security Events**: Failed login attempts, admin actions

**Infrastructure Metrics:**
- 🖥️ **Memory Usage**: Application memory consumption
- 🖥️ **CPU Utilization**: Processing load
- 🗄️ **Database Connections**: Connection pool health
- 📡 **Network Latency**: External API response times

### Automated Alerts

**Critical (Immediate Response):**
- 🚨 Database connection failures
- 🚨 Authentication service outages  
- 🚨 Payment processing errors
- 🚨 Security breach attempts

**Warning (Monitor Closely):**
- ⚠️ External API rate limiting
- ⚠️ High error rates (>5%)
- ⚠️ Slow response times (>2s)
- ⚠️ Background service failures

---

## Deployment Checklist

### Before Deployment

- [ ] ✅ All tests passing (172 tests)
- [ ] ✅ Database migrations reviewed and ready
- [ ] ✅ Environment variables configured
- [ ] ✅ External API keys valid and tested
- [ ] ✅ Performance benchmarks met
- [ ] ✅ Security scan completed
- [ ] ✅ Backup procedures verified

### During Deployment

- [ ] ✅ Apply database migrations first
- [ ] ✅ Deploy application code
- [ ] ✅ Verify health check endpoints
- [ ] ✅ Test critical user flows
- [ ] ✅ Monitor error rates and performance
- [ ] ✅ Validate external integrations

### After Deployment

- [ ] ✅ Confirm all services operational
- [ ] ✅ Review application logs for errors
- [ ] ✅ Monitor user activity patterns
- [ ] ✅ Verify background services running
- [ ] ✅ Check external API call success rates

---

## Quick Troubleshooting Guide

### Common Issues & Solutions

| Issue | Symptoms | Solution |
|-------|----------|----------|
| **Database Connection** | 500 errors, timeout exceptions | Check connection string, database availability |
| **JWT Validation** | 401 Unauthorized responses | Verify JWT secret key, token expiration |
| **External API Limits** | CoinGecko rate limit errors | Review caching strategy, API key status |
| **Memory Leaks** | Increasing memory usage over time | Check for undisposed resources, optimize caching |
| **Slow Performance** | High response times | Analyze database queries, check external API latency |

### Debug Commands

```bash
# Check application health
curl https://api.wallet.staxs.dev/health

# View application logs
docker logs [container_id] --tail 100 --follow

# Test database connection
dotnet ef database update --dry-run

# Run specific test categories
dotnet test --filter "Category=Integration"

# Check external API connectivity  
curl -H "User-Agent: StaxsWallet/1.0" "https://api.coingecko.com/api/v3/ping"
```

---

## Summary

**High Maintenance** (Regular Updates Required):
- 🔧 Business logic and service implementations
- 🔧 Entity models and database schema
- 🔧 API controllers and endpoint logic
- 🔧 External service integrations
- 🔧 Configuration and environment setup

**Low Maintenance** (Framework Managed):
- 🤖 Database migrations (generated)
- 🤖 API documentation (auto-generated)
- 🤖 Authentication/authorization (configured once)
- 🤖 HTTP serialization (framework handled)
- 🤖 Dependency injection (framework managed)

**Key Principle**: Focus your maintenance efforts on business logic and integrations. Let the framework handle infrastructure concerns. When in doubt, prefer configuration over custom implementation.