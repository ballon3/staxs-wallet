# Railway (Backend + Postgres)

## Service Settings

- Root directory: `apps/api`
- Build: `dotnet publish Staxs.Wallet.Api/Staxs.Wallet.Api.csproj -c Release -o /opt/railway/app`
- Start: `dotnet /opt/railway/app/Staxs.Wallet.Api.dll`

The API reads `PORT` and binds to `0.0.0.0`.

## Required Environment Variables

- `ASPNETCORE_ENVIRONMENT=Production`
- `JWT_SECRET_KEY=<long random string>`
- `CORS_ORIGINS=https://<your-frontend-domain>,http://localhost:5173`

Database (prefer Railway-provided):

- `DATABASE_URL=postgresql://...` (recommended)

Optional integrations:

- `COINGECKO_API_KEY=<your key>`
- `COINGECKO_BASE_URL=https://api.coingecko.com/api/v3` (demo) or `https://pro-api.coingecko.com/api/v3` (pro)
- `COINGECKO_API_KEY_HEADER=x-cg-demo-api-key` (demo) or `x-cg-pro-api-key` (pro)

## Verification

- Health: `GET /health`
- Swagger: `GET /swagger`
