# Backend Architecture (.NET)

This doc explains the backend structure under `apps/api/` with an emphasis on:

- What you actively maintain vs what is mostly framework/tooling output
- How requests flow through the code
- What the “boring” ASP.NET / EF Core pieces are doing

## Project Layout

Location: `apps/api/`

- `Staxs.Wallet.Api` (ASP.NET Core host)
  - Owns: controllers, middleware, `Program.cs`, EF migrations, runtime configuration
  - Primary concern: HTTP boundary and bootstrapping
- `Staxs.Wallet.Application` (use-cases contracts)
  - Owns: DTOs, service interfaces, validators
  - Primary concern: app-level contracts and input validation
- `Staxs.Wallet.Domain` (core model)
  - Owns: entities + enums + domain rules
  - Primary concern: business concepts, not infrastructure
- `Staxs.Wallet.Infrastructure` (adapters)
  - Owns: EF Core `AppDbContext`, implementations of application services, integrations (CoinGecko), background services
  - Primary concern: database/external IO and concrete implementations
- `Staxs.Wallet.Tests` (xUnit)
  - Owns: unit/integration tests (often using InMemory EF + `WebApplicationFactory`)

### Dependency Direction

The intended dependency flow is:

```mermaid
flowchart LR
  Api[Staxs.Wallet.Api
  (Controllers/Middleware/Program)] --> Application[Staxs.Wallet.Application
  (DTOs/Interfaces/Validators)]
  Api --> Infrastructure[Staxs.Wallet.Infrastructure
  (EF/Services/Integrations)]
  Infrastructure --> Application
  Infrastructure --> Domain[Staxs.Wallet.Domain
  (Entities/Enums)]
  Application --> Domain
```

Key idea: `Domain` should not reference ASP.NET, EF Core, HttpClient, etc.

## What You Maintain vs What’s Generated

### Actively Maintained (you change often)

- `Staxs.Wallet.Api/Controllers/*`
  - API endpoints and mapping HTTP <-> DTOs
- `Staxs.Wallet.Api/Middleware/*`
  - error handling, consistent response formatting
- `Staxs.Wallet.Application/DTOs/*`
  - request/response shapes
- `Staxs.Wallet.Application/Services/*` (interfaces)
  - service boundaries (ports)
- `Staxs.Wallet.Infrastructure/Services/*`
  - business behavior implementation (conversion, payment, admin, dashboard)
- `Staxs.Wallet.Infrastructure/Data/*`
  - `AppDbContext`, entity mappings/config
- `Staxs.Wallet.Tests/*`
  - tests and fixtures

### Mostly Tooling-Generated (you rarely edit)

- `Staxs.Wallet.Api/Migrations/*`
  - EF Core migrations (`dotnet ef migrations add ...`)
  - You typically do not hand-edit these

### “Boring Framework Stuff” (you maintain, but it’s mostly configuration)

- `Staxs.Wallet.Api/Program.cs`
  - Dependency Injection registration
  - Middleware ordering
  - Auth configuration (JWT)
  - EF Core provider configuration
  - CORS/Swagger/Health checks
- `Properties/launchSettings.json`
  - local dev profiles
- `*.csproj`
  - dependencies and project references

## Request Flow (End-to-End)

At runtime, most requests follow this path:

```mermaid
sequenceDiagram
  autonumber
  participant C as Client (Web)
  participant A as ASP.NET Core Pipeline
  participant M as GlobalExceptionHandlerMiddleware
  participant Ctrl as Controller
  participant S as Application Service (interface)
  participant Impl as Infrastructure Service (impl)
  participant DB as EF Core / Postgres
  participant Ext as External API (CoinGecko)

  C->>A: HTTP request
  A->>M: Middleware runs (exceptions -> JSON)
  A->>A: AuthN/AuthZ (JWT) if required
  A->>Ctrl: Route matches controller action
  Ctrl->>S: Call service interface
  S->>Impl: Concrete implementation via DI
  alt DB work
    Impl->>DB: Query/Save via AppDbContext
  end
  alt External call
    Impl->>Ext: HttpClient call
  end
  Impl-->>Ctrl: Result/DTO
  Ctrl-->>C: JSON response
```

### Why Controllers Should Stay Thin

Controllers are easiest to break accidentally (HTTP details, auth, status codes). Keeping logic in services means:

- easier testing (services tested without HTTP)
- consistent behavior across endpoints
- controllers focus on “transport” details only

## What `Program.cs` Is Doing (High Level)

In `Staxs.Wallet.Api/Program.cs` you’ll see these standard responsibilities:

- Load environment variables (local `.env` for dev)
- Configure hosting port (`PORT` for Railway)
- Configure EF Core
  - `Testing` uses InMemory
  - otherwise uses Postgres (Railway `DATABASE_URL` or local `POSTGRES_*`)
- Configure JWT auth (`AddJwtBearer`)
- Add Swagger
- Register validators (FluentValidation)
- Register your services into DI (`AddScoped<Interface, Implementation>()`)
- Configure CORS for frontend origins
- Add health checks and map `/health`
- On startup: migrate DB + seed initial data

Most of this is “normal ASP.NET Core hosting glue”. The two parts that tend to grow over time are:

- service registration (lots of `AddScoped` lines)
- environment/database parsing

Teams often refactor those into extension methods later (purely for readability).

## EF Core Notes (Migrations, DbContext)

- EF Migrations are stored in `Staxs.Wallet.Api/Migrations`.
  - This is fine; it means the API project is the “migrations assembly”.
- `AppDbContext` lives in Infrastructure.
  - It is the unit of work EF uses to query and persist entities.

When you change a domain entity in a way that affects persistence, the usual loop is:

1. Update entity / mapping
2. `dotnet ef migrations add <Name> --project apps/api/Staxs.Wallet.Api`
3. `dotnet ef database update --project apps/api/Staxs.Wallet.Api`

## Quick “What Should I Read First?”

If you want the fastest understanding of the system behavior:

1. `apps/api/Staxs.Wallet.Api/Program.cs` (wiring and runtime pipeline)
2. `apps/api/Staxs.Wallet.Api/Controllers/*` (what endpoints exist)
3. `apps/api/Staxs.Wallet.Infrastructure/Services/*` (where most behavior is)
4. `apps/api/Staxs.Wallet.Infrastructure/Data/AppDbContext.cs` (persistence)
5. `apps/api/Staxs.Wallet.Domain/Entities/*` (core data model)
6. `apps/api/Staxs.Wallet.Tests/*` (truth about expected behavior)

## Common Cleanup Targets (Optional)

These are normal “next iteration” improvements, not urgent:

- Move repeated background styles / error response patterns into shared helpers
- Consolidate exception handling: prefer middleware mapping over per-controller try/catch unless there’s a concrete reason
- Split `Program.cs` wiring into `AddXyz(...)` extension methods once it becomes hard to scan
