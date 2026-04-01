---
title: Developer Quickstart
---

# Developer Quickstart

## Prerequisites

- Node.js (see `.nvmrc`)
- .NET SDK (see `apps/api` target framework)
- Docker (recommended for local Postgres)

## Install

```bash
make install-dev
```

## Run Locally

```bash
make run-api
make run-web
```

- Web: `http://localhost:5173`
- API health: `http://localhost:5200/health`
- Swagger: `http://localhost:5200/swagger`

## Tests

```bash
dotnet test apps/api/
npm -C apps/web run type-check
npm -C apps/web run build
```

## Deploy

Start with: [`/infra/deployment`](../infra/deployment.md)
