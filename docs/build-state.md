# Staxs Wallet Build State

## Current objective
Get a working Day 1 foundation:
- repo scaffolded
- frontend running
- backend running
- auth working
- DB connected
- wallet accounts auto-created
- dashboard endpoint and page working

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

## Next tasks
- [ ] Scaffold repo
- [ ] Scaffold frontend
- [ ] Scaffold backend
- [ ] Create DB schema/entities
- [ ] Add JWT auth
- [ ] Add register/login endpoints
- [ ] Auto-create BTC/USD/EUR accounts on signup
- [ ] Add dashboard endpoint
- [ ] Build dashboard page
- [ ] Seed demo users

## Notes
- Use Uniswap-inspired clarity for convert UI later
- Bounties come after auth/dashboard