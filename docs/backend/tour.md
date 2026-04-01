# Backend Tour (C#/.NET)

This is a guided walkthrough of the backend under `apps/api/` to help you learn:

- How ASP.NET Core apps are structured
- Dependency Injection (DI) and service lifetimes
- EF Core basics (DbContext, migrations, queries)
- Common C# patterns used in this repo (async/await, LINQ, DTOs)

## 1. Start At The Host: `Program.cs`

File: `apps/api/Staxs.Wallet.Api/Program.cs`

What to look for:

- Hosting config (port binding for Railway): `PORT` -> `UseUrls(...)`
- Middleware order:
  - global exception handling
  - Swagger
  - HTTPS redirection
  - CORS
  - auth (`UseAuthentication`, `UseAuthorization`)
- Dependency Injection registrations: `AddScoped<IThing, Thing>()`
- EF Core configuration:
  - `Testing` uses InMemory
  - otherwise Postgres via `DATABASE_URL` or `POSTGRES_*`
- Startup work:
  - `MigrateAsync()`
  - seeding via `ISeedService`

If you understand `Program.cs`, you understand how the app boots.

## 2. Understand The Layers

### Domain (`Staxs.Wallet.Domain`)

Where business concepts live (entities/enums). Goal: keep it pure.

### Application (`Staxs.Wallet.Application`)

Interfaces (ports) + DTOs + validation.

### Infrastructure (`Staxs.Wallet.Infrastructure`)

Implementations that touch the database, external APIs, background jobs.

### API (`Staxs.Wallet.Api`)

HTTP controllers and middleware.

## 3. Trace One Flow: Login

Goal: learn controllers, validation, service calls, and JWT.

Suggested trace (actual paths in this repo):

1. Controller: `apps/api/Staxs.Wallet.Api/Controllers/AuthController.cs`
2. DTOs + validators: `apps/api/Staxs.Wallet.Application/DTOs/Auth/*`
3. Service interface(s): `apps/api/Staxs.Wallet.Application/Services/IAuthService.cs` and `IJwtService.cs`
4. Implementation(s): `apps/api/Staxs.Wallet.Infrastructure/Services/AuthService.cs` and `JwtService.cs`
5. Persistence: `apps/api/Staxs.Wallet.Infrastructure/Data/AppDbContext.cs` + `apps/api/Staxs.Wallet.Domain/Entities/User.cs`

What to pay attention to (C#/.NET fundamentals):

- `async`/`await` + `Task<T>`: nearly everything is async; trace how it composes
- DI (Dependency Injection): controller constructors get interfaces, not concrete types
- validation: FluentValidation runs before services do real work
- errors: exceptions bubble to the global exception middleware (vs controller try/catch)
- JWT claims: how the token is built and then turned back into `ClaimsPrincipal`

Mini exercise:

- Put a breakpoint in `AuthController.Login` and step into the service. Watch the injected dependencies.

## 4. Trace One Flow: Conversion (Ledger)

Goal: learn EF Core transactions, invariants, and how ledger entries are created.

Suggested trace:

1. Controller: `apps/api/Staxs.Wallet.Api/Controllers/ConversionsController.cs`
2. Service: `apps/api/Staxs.Wallet.Infrastructure/Services/ConversionService.cs`
3. Entity model: `apps/api/Staxs.Wallet.Domain/Entities/Transaction.cs` and wallet/account entities
4. Data access: `apps/api/Staxs.Wallet.Infrastructure/Data/AppDbContext.cs`

What to look for:

- conversions create two ledger entries (debit/credit) linked by `ReferenceGroupId`
- why a ledger-centric model means “one user action” can generate multiple rows
- atomicity: where EF Core transactions are used to keep balances + ledger consistent

Mini exercise:

- Find where the two `Transaction` rows are created and how `ReferenceGroupId` is assigned.

## 5. EF Core Basics In This Repo

Key files:

- `apps/api/Staxs.Wallet.Infrastructure/Data/AppDbContext.cs`
- `apps/api/Staxs.Wallet.Api/Migrations/*` (generated)

Things to learn:

- `DbSet<T>` represents a table
- LINQ queries are translated into SQL (most of the time)
- `Include(...)` loads related entities
- migrations are generated snapshots of schema changes

Mini exercise:

- Search for a query using `Include(...)` and identify which navigation property it loads.

## 6. ASP.NET Core Fundamentals (In This Repo)

Concepts you’ll keep seeing:

- Middleware: code that wraps every request (exception handling, auth)
- Controllers: your HTTP endpoints
- Model binding: JSON request -> C# DTO
- Filters/attributes: e.g. `[Authorize]`
- DI scopes: request-scoped services via `AddScoped`

## 7. Testing Fundamentals

Project: `apps/api/Staxs.Wallet.Tests`

Start here:

- Integration-ish: tests that use `Microsoft.AspNetCore.Mvc.Testing` (`WebApplicationFactory`)
- Unit-ish: services tested with InMemory EF and/or mocks

Mini exercise:

- Pick one passing test that calls an HTTP endpoint and trace which controller action it hits.

## 8. Exercises (Fast Way To Learn)

1. Add a small log line in a service and confirm it shows in Railway logs.
2. Add a new validation rule (FluentValidation) and see the error response format.
3. Write a test for a “negative amount” conversion and ensure it fails as expected.
4. Change one DTO field and see where frontend types need to update.
