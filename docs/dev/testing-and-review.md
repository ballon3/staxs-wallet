# Testing and Review

## Backend Tests

Run all backend tests:

```bash
dotnet test apps/api/
```

## Frontend Checks

```bash
npm -C apps/web run type-check
npm -C apps/web run build
```

## Debugging Tips

- Use Swagger: `/swagger`
- Health endpoint: `/health`
- If auth fails: confirm `JWT_SECRET_KEY` is set and tokens are being sent as `Authorization: Bearer <token>`
