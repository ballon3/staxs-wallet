# Staxs Wallet Build State

## Current objective
Get a working Day 1 foundation:
- ✅ repo scaffolded
- ✅ frontend running
- ✅ backend running
- ✅ auth working
- ✅ DB connected
- ✅ wallet accounts auto-created
- ✅ dashboard endpoint and page working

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
- ✅ **Unit Test Suite**: 26 comprehensive unit tests covering all core business logic
- ✅ **Learning-Focused Tests**: Each test includes educational comments explaining C# concepts
- ✅ **Test Coverage**: AuthService (10 tests), WalletService (8 tests), Controllers (8 tests)
- ✅ **Review Workflow**: Documented process for incremental learning and feedback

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

## Next tasks
- [ ] Fix integration tests (resolve database provider conflicts)
- [ ] Test full auth flow (frontend + backend integration)
- [ ] Add user search endpoint  
- [ ] Add payments/transfer endpoints
- [ ] Add conversion endpoints
- [ ] Deploy to staging (Vercel + Railway)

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