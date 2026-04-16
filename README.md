# Staxs Wallet

Modern web wallet for BTC/USD/EUR balances with Google authentication, live price feeds, and a full administrative back office.

## Environments

| Environment | Frontend | API |
|-------------|----------|-----|
| Production  | https://wallet.staxs.dev | https://api.staxs.dev |
| Development | https://dev.staxs.dev *(DNS pending)* | https://api.staxs.dev |

## Live Demo

- Frontend: https://wallet.staxs.dev
- API health: https://api.staxs.dev/health
- API Swagger: https://api.staxs.dev/swagger

## Process Checklist

### Required Features
- ✅ Secure email/password + Google auth flows
- ✅ Dashboard balances in BTC/USD/EUR with live conversion rates
- ✅ Transaction history, price chart, conversions, send money
- ✅ Admin tools (top-up, ban, freeze/unfreeze)
- ✅ Clean architecture: controllers → services → EF Core
- ✅ Comprehensive README + deployment docs

### Nice-to-Have Enhancements
- ✅ Google OAuth + Firebase integration
- ✅ Real BTC pricing via CoinGecko
- ✅ Live demo deployments
- ✅ Automated inactivity auto-freeze background job (see below)
- ✅ Unit tests across services/controllers
- 🔄 Auto-freeze job runs hourly and freezes accounts with no transactions for 90+ days

## Auto-Freeze Background Job

- Runs as a hosted service inside the API.
- Default behaviour: freeze accounts inactive for 90 days, check every 24 hours.
- Configurable via environment variables:
  - `AUTO_FREEZE_INACTIVITY_DAYS` (default `90`)
  - `AUTO_FREEZE_CHECK_INTERVAL_MINUTES` (default `1440`)
- Creates an `AdminAction` audit entry for each frozen account.

## Development Setup

### Prerequisites

- Node.js `24` (see `.nvmrc`)
- .NET SDK `10.x`
- Docker (recommended for local Postgres)

### 1. Install Dependencies

```bash
make install-dev
```

### 2. Start a Local Postgres (Docker)

```bash
docker run --name staxs-postgres \
  -e POSTGRES_DB=staxs_wallet_dev \
  -e POSTGRES_USER=staxs_user \
  -e POSTGRES_PASSWORD=testpass \
  -p 5432:5432 \
  -d postgres:15
```

### 3. Configure API Environment

Create `apps/api/Staxs.Wallet.Api/.env` from the template:

```bash
cp apps/api/Staxs.Wallet.Api/.env.example apps/api/Staxs.Wallet.Api/.env
```

At minimum, set `JWT_SECRET_KEY` to a long random string (32+ chars).

### 4. Configure Web Environment

Create `apps/web/.env` from the template:

```bash
cp apps/web/.env.example apps/web/.env
```

For local dev, ensure `VITE_API_BASE_URL=http://localhost:5200`. Firebase values are required for Google sign-in.

### 5. Run Locally

```bash
make run-api
make run-web
```

- Web: http://localhost:5173
- API health: http://localhost:5200/health
- API Swagger: http://localhost:5200/swagger

### Useful Commands

```bash
make install-dev      # Restore backend + frontend dependencies
make run-api          # Launch ASP.NET Core API locally
make run-web          # Launch Vite dev server
make docker-build     # Build production API image (Dockerfile.railway)
make docker-test      # Build + run container, hit /health
```

## Testing & CI

- `dotnet test apps/api/`
- `npm run type-check` (in `apps/web`)
- `npm run build` (in `apps/web`)
- GitHub Actions pipeline builds/tests both backend and frontend.

## Test Accounts

Seeded on first run of the API:

- Admin: `admin@staxs.dev` / `Admin123!`
- Users: `ryan@example.com` / `Password123!`
- Users: `miles@example.com` / `Password123!`
- Users: `alex@example.com` / `Password123!`

## Documentation

All markdown references live under [`/docs`](./docs). Start with [`docs/README.md`](./docs/README.md).

## Docker Verification

The provided `Dockerfile.railway` builds, publishes, and runs the API with health checks suitable for both Railway and AWS ECS Fargate. Use `make docker-build` and `make docker-test` to validate images locally before pushing.

## AWS Terraform

An AWS migration stack for ECS Fargate now lives in [`infra/terraform/aws-ecs-fargate`](./infra/terraform/aws-ecs-fargate) with a two-phase Railway-to-AWS migration path documented in [`docs/infra/aws-ecs-fargate.md`](./docs/infra/aws-ecs-fargate.md).

---

For deeper details (API contracts, OAuth setup, deployment scripts), explore the `/docs` folder.
