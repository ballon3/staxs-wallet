# Staxs Wallet

Modern web wallet for BTC/USD/EUR balances with Google authentication, live price feeds, and a full administrative back office.

## Environments

| Environment | Frontend | API |
|-------------|----------|-----|
| Production  | https://wallet.staxs.dev | https://api.staxs.dev |
| Development | https://dev.staxs.dev *(DNS pending)* | https://api.staxs.dev |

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

1. Install prerequisites: Node 20+, .NET 10, Docker
2. Run `make install-dev` – restores .NET projects and installs frontend deps
3. Start services:
   - `make run-api`
   - `make run-web`
4. Visit `http://localhost:5173`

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
- `npm run test` (if/when added to web)
- GitHub Actions pipeline builds/tests both backend and frontend.

## Documentation

All markdown references live under [`/docs`](./docs). Key entries:

- `deployment-guide.md` – Railway + Vercel configuration
- `dev-environment-setup.md` – dev.staxs.dev setup + DNS steps
- `domain-setup-guide.md` / `squarespace-dns-checklist.md`
- `review-and-test-workflow.md` – end-to-end QA process

## Docker Verification

The provided `Dockerfile.railway` builds, publishes, and runs the API with health checks suitable for Railway. Use `make docker-build` and `make docker-test` to validate images locally before pushing.

---

For deeper details (API contracts, OAuth setup, deployment scripts), explore the `/docs` folder.
