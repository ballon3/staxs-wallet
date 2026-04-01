# Staxs Wallet Build State

## Current objective
**Phase 1 (Day 1 Foundation)**: ✅ COMPLETE
- ✅ repo scaffolded
- ✅ frontend running  
- ✅ backend running
- ✅ auth working
- ✅ DB connected
- ✅ wallet accounts auto-created
- ✅ dashboard endpoint and page working
- ✅ comprehensive testing infrastructure
- ✅ documentation complete

**Phase 2 (Assessment Features)**: 🚧 IN PROGRESS
- Add missing assessment requirements (P2P transfers, conversion, admin features)
- Enhance security and validation
- Complete Bitcoin price integration
- Full frontend/backend integration testing

## Locked stack
- Frontend: React + Vite + TypeScript + Tailwind + shadcn/ui + TanStack Query + React Router
- Backend: ASP.NET Core Web API + EF Core + PostgreSQL + JWT + Swagger
- Deploy: Vercel frontend, Railway API + Postgres
- Product name: Staxs Wallet
- Domain: wallet.staxs.dev
- API domain: api.wallet.staxs.dev

## Rules
- Backend is the source of truth for API contracts.
- Frontend must follow `docs/api-contracts.md`.
- Do not introduce ZBD yet.
- Keep core provider-agnostic.
- Ledger is the source of truth for balances.

## Day 1 scope
- Auth
- Wallet accounts
- Dashboard
- Basic app shell
- Seed demo/admin users

## Completed backend tasks
- ✅ Scaffold repo
- ✅ Scaffold backend (4-layer architecture: API, Application, Domain, Infrastructure)
- ✅ Create DB schema/entities (User, WalletAccount, Transaction, Workspace, WorkspaceMember, Bounty, ExchangeRate, AdminAction)
- ✅ Add JWT auth with BCrypt password hashing
- ✅ Add register/login/me endpoints
- ✅ Auto-create BTC/USD/EUR accounts on signup
- ✅ Add dashboard endpoint with balances, rates, price history, recent transactions
- ✅ Seed demo users (admin@staxs.dev, ryan@example.com, miles@example.com, alex@example.com)
- ✅ EF Core migrations and PostgreSQL integration
- ✅ Health checks
- ✅ CORS configuration for frontend

## Working endpoints
- POST /api/auth/register
- POST /api/auth/login  
- GET /api/auth/me (protected)
- GET /api/dashboard (protected)
- GET /health

## Seeded test accounts
- Admin: email=admin@staxs.dev, password=Admin123! (1 BTC, 100k USD, 50k EUR)
- Demo users: ryan@example.com, miles@example.com, alex@example.com (password=Password123!)

## Testing & Code Review Setup ✅ 
- ✅ **Code Review Agent**: Automated analysis of C#/.NET best practices, security, and architecture
- ✅ **Unit Test Suite**: 26 comprehensive unit tests covering all core business logic (ALL PASSING)
- ✅ **Integration Test Suite**: 16 HTTP/API integration tests with WebApplicationFactory  
- ✅ **Test Infrastructure Fixed**: Resolved database provider conflicts, JWT config issues
- ✅ **Test Environment**: InMemory database for testing vs PostgreSQL for development
- ✅ **Test Coverage**: AuthService (15 tests), WalletService (8 tests), Controllers (3 tests), Integration (16 tests)
- ✅ **Documentation**: Comprehensive API README with migration commands and test instructions

## Completed frontend tasks  
- ✅ Scaffold Vite React TypeScript project in apps/web
- ✅ Configure Tailwind CSS and shadcn/ui setup  
- ✅ Set up React Router with public (/login, /register) and protected (/dashboard) routes
- ✅ Create TypeScript interfaces matching API contracts
- ✅ Set up TanStack Query with auth-aware API client
- ✅ Implement auth context and JWT storage (localStorage)
- ✅ Build login page with form validation
- ✅ Build register page with form validation  
- ✅ Build dashboard page with balance cards and recent transactions
- ✅ Add environment configuration for API base URL
- ✅ Build successful with all TypeScript checks passing
- ✅ Dev server running on http://localhost:5174

## Next tasks (Assessment Completion)
- [ ] **Input Validation**: Add FluentValidation for DTOs and global error handling 
- [ ] **P2P Transfers**: Implement peer-to-peer money transfer endpoints and validation
- [ ] **Currency Conversion**: Add conversion between user's own wallet accounts  
- [ ] **Admin Features**: Ban/freeze/unfreeze users, top-up functionality
- [ ] **Bitcoin Price Chart**: Integrate live/mock Bitcoin price data for dashboard
- [ ] **Full Frontend Integration**: Test complete auth + dashboard flow
- [ ] **Deploy to Staging**: Vercel frontend + Railway backend deployment

## Recently Completed ✅
- ✅ **Integration Tests Fixed**: Resolved database provider conflicts and JWT configuration
- ✅ **Test Infrastructure**: 26 unit + 16 integration tests with proper isolation  
- ✅ **API Documentation**: Comprehensive README with setup, migration, and test instructions
- ✅ **Clean Architecture**: All layers properly implemented with dependency injection

## Backend architecture
- Clean Architecture with 4 layers
- JWT authentication with 1-hour expiration
- Ledger-based balance tracking
- All balance changes recorded as transactions
- Banned/frozen user guards in place
- Seeded exchange rates (BTC/USD: 70k, BTC/EUR: 64.5k, USD/EUR: 0.92)

## Notes
- Use Uniswap-inspired clarity for convert UI later
- Bounties come after auth/dashboard