# Staxs Wallet Backend Documentation

*Comprehensive documentation for developers, architects, and stakeholders*

## Documentation Overview

This folder contains detailed documentation for the Staxs Wallet backend system, organized by audience and use case.

### 📋 Documentation Structure

| Document | Audience | Purpose |
|----------|----------|---------|
| **[System Overview](./system-overview.md)** | 👥 **All Stakeholders** | High-level system understanding, business flows |
| **[Architecture Guide](./architecture-overview.md)** | 🏗️ **Architects & Senior Devs** | Technical deep-dive, design patterns |
| **[Maintenance Guide](./maintenance-guide.md)** | 🔧 **DevOps & Developers** | Day-to-day operations, troubleshooting |
| **[Original Architecture](./architecture.md)** | 📚 **Reference** | Legacy documentation |
| **[System Tour](./tour.md)** | 🎯 **New Developers** | Getting started guide |

---

## Quick Start Guide

### For New Developers
1. 📖 Start with **[System Overview](./system-overview.md)** for business context
2. 🎯 Follow **[System Tour](./tour.md)** for hands-on introduction  
3. 🏗️ Read **[Architecture Guide](./architecture-overview.md)** for technical depth
4. 🔧 Reference **[Maintenance Guide](./maintenance-guide.md)** for operations

### For Architects & Design Engineers
1. 🏗️ **[Architecture Guide](./architecture-overview.md)** - Core architectural patterns
2. 📋 **[System Overview](./system-overview.md)** - Business requirements and flows
3. 🔧 **[Maintenance Guide](./maintenance-guide.md)** - Operational considerations

### For DevOps & Operations Teams
1. 🔧 **[Maintenance Guide](./maintenance-guide.md)** - Primary operational reference
2. 📋 **[System Overview](./system-overview.md)** - Deployment architecture
3. 🏗️ **[Architecture Guide](./architecture-overview.md)** - External dependencies

### For Product Managers & Stakeholders  
1. 📋 **[System Overview](./system-overview.md)** - Business capabilities and user flows
2. 🏗️ **[Architecture Guide](./architecture-overview.md)** - Technical capabilities and limitations

---

## Architecture Summary

### 🏗️ **Clean Architecture Implementation**
- **4-Layer Design**: API → Application → Infrastructure → Domain
- **Dependency Inversion**: Business logic independent of frameworks
- **Testability**: 172 comprehensive tests covering all layers

### 💰 **Multi-Currency Digital Wallet**
- **Supported Currencies**: Bitcoin (BTC), US Dollars (USD), Euros (EUR)
- **Account Structure**: One wallet account per currency per user  
- **Transaction Types**: Transfers, conversions, bounty payments, admin actions

### 🔐 **Enterprise Security**
- **Authentication**: JWT tokens + Google OAuth integration
- **Authorization**: Role-based access (Admin/User) with granular permissions
- **Account Management**: Freeze, ban, and audit capabilities
- **Audit Trail**: Comprehensive logging of all financial operations

### 🌐 **External Integrations**
- **CoinGecko API**: Real-time cryptocurrency prices and exchange rates
- **Google OAuth**: Third-party authentication via Firebase
- **PostgreSQL**: Production-grade database with ACID compliance
- **Railway Platform**: Cloud deployment with auto-scaling

### 📊 **Production Ready**
- **Testing**: 172 automated tests with comprehensive coverage
- **Monitoring**: Health checks, performance metrics, error tracking  
- **Deployment**: CI/CD pipeline with Railway (backend) + Vercel (frontend)
- **Documentation**: Complete API documentation via Swagger

---

## Key Features

### 💸 **Payment Operations**
```
✅ Peer-to-peer money transfers
✅ Real-time currency conversion  
✅ Transaction history and tracking
✅ Balance management across currencies
✅ Exchange rate monitoring
```

### 👥 **User Management**
```
✅ Email and Google OAuth registration
✅ JWT-based authentication
✅ Role-based authorization
✅ Account freezing and banning
✅ User search and discovery
```

### 🏢 **Workspace Collaboration**
```
✅ Multi-user workspace creation
✅ Bounty system for task rewards
✅ Collaborative fund management
✅ Team member role assignment
```

### 🛡️ **Administrative Controls**
```
✅ User account management
✅ Balance top-up capabilities
✅ Account status controls
✅ Comprehensive audit logging
✅ System monitoring and health checks
```

---

## Technology Stack

### Backend Framework
- **ASP.NET Core 10.0** - Modern web API framework
- **C# .NET** - Primary programming language
- **Entity Framework Core** - Object-relational mapping
- **PostgreSQL** - Primary data storage
- **xUnit + FluentAssertions** - Testing framework

### External Services
- **CoinGecko API** - Cryptocurrency market data
- **Google OAuth** - Third-party authentication
- **Railway** - Cloud hosting and deployment
- **JWT** - Stateless authentication tokens

### Development Tools
- **Docker** - Containerization for deployment
- **Swagger/OpenAPI** - API documentation
- **GitHub Actions** - CI/CD pipeline
- **FluentValidation** - Input validation framework

---

## Development Standards

### Code Quality
- ✅ **Clean Architecture** patterns enforced
- ✅ **SOLID Principles** throughout codebase  
- ✅ **Dependency Injection** for all services
- ✅ **Comprehensive Testing** with 172 tests
- ✅ **Input Validation** with FluentValidation

### Security Standards
- ✅ **JWT Authentication** with secure key management
- ✅ **BCrypt Password Hashing** for user credentials
- ✅ **OAuth Integration** with proper token validation
- ✅ **SQL Injection Prevention** via Entity Framework
- ✅ **HTTPS Enforcement** across all endpoints

### Performance Standards
- ✅ **Sub-500ms API Response Times** for most endpoints
- ✅ **Database Query Optimization** with strategic indexing
- ✅ **Caching Strategies** for external API calls
- ✅ **Connection Pooling** for database efficiency
- ✅ **Background Processing** for non-critical operations

---

## Monitoring & Observability

### Application Metrics
- 📊 **API Performance**: Response times, error rates, throughput
- 📊 **Database Health**: Query performance, connection pool status
- 📊 **External APIs**: CoinGecko response times, rate limiting
- 📊 **User Activity**: Registration rates, transaction volumes

### Business Metrics  
- 💰 **Financial Operations**: Transaction volumes, conversion rates
- 👥 **User Engagement**: Active users, session duration
- 🏢 **Workspace Activity**: Bounty creation, team collaboration
- 🔒 **Security Events**: Failed logins, admin actions

### Infrastructure Metrics
- 🖥️ **System Resources**: CPU, memory, disk usage
- 🌐 **Network Health**: Latency, bandwidth utilization
- 🗄️ **Database Performance**: Query execution times, index usage
- 📡 **External Dependencies**: API availability, response times

---

## Support & Maintenance

### Regular Maintenance Tasks
- 🔄 **Security Updates**: Monthly dependency updates
- 🔄 **Database Maintenance**: Weekly performance optimization
- 🔄 **Log Rotation**: Daily log cleanup and archiving
- 🔄 **Backup Verification**: Weekly backup integrity checks

### Monitoring & Alerts
- 🚨 **Critical Alerts**: Database failures, payment errors
- ⚠️ **Warning Alerts**: High error rates, performance degradation
- 📈 **Trending Alerts**: Resource utilization, user growth patterns
- 🔔 **Informational**: Deployment status, scheduled maintenance

### Troubleshooting Resources
- 🛠️ **Runbooks**: Step-by-step problem resolution guides
- 📋 **Checklists**: Pre/post deployment verification steps
- 🔍 **Debug Commands**: Common diagnostic and testing commands
- 📞 **Escalation Procedures**: When and how to escalate issues

---

## Contributing

### Documentation Updates
When updating the backend system, please ensure:

1. **Update Relevant Documentation** - Modify the appropriate guides in this folder
2. **Review Cross-Dependencies** - Check if changes affect multiple documents
3. **Validate Examples** - Ensure code examples remain accurate and functional
4. **Update Version Information** - Reflect any technology or framework updates

### Documentation Standards
- ✅ **Clear Audience Targeting** - Specify who should read each document
- ✅ **Practical Examples** - Include relevant code samples and configurations
- ✅ **Visual Diagrams** - Use Mermaid diagrams for complex relationships
- ✅ **Current Information** - Keep all technical details up to date

---

## Related Documentation

### API Documentation
- 🌐 **Swagger UI**: Available at `/swagger` when running the backend
- 📝 **API Contracts**: See `/docs/api/contracts.md` for endpoint specifications

### Frontend Documentation  
- ⚛️ **React Frontend**: Documentation in `/docs/frontend/` (if available)
- 🔗 **Integration Guide**: How frontend consumes these backend APIs

### Deployment Documentation
- 🚀 **Railway Setup**: Cloud deployment configuration and procedures
- 🏗️ **Infrastructure**: Database setup, environment configuration

This documentation is designed to grow with the system. As new features are added or architecture evolves, please update the relevant guides to maintain accuracy and usefulness.