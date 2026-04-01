# Staxs Wallet API Contracts

This file is the shared source of truth for backend and frontend agents.

## Rules

- Backend owns the API contract
- Frontend must follow these contracts exactly
- Do NOT rename fields without updating this file
- Prefer additive changes over breaking changes
- Keep responses consistent and predictable

---

# Auth

## POST /api/auth/register

### Request
```json
{
  "email": "ryan@example.com",
  "username": "ryan",
  "password": "StrongPassword123!"
}
````

### Response

```json
{
  "token": "jwt",
  "user": {
    "id": "uuid",
    "email": "ryan@example.com",
    "username": "ryan",
    "role": "user"
  }
}
```

---

## POST /api/auth/login

### Request

```json
{
  "email": "ryan@example.com",
  "password": "StrongPassword123!"
}
```

### Response

```json
{
  "token": "jwt",
  "user": {
    "id": "uuid",
    "email": "ryan@example.com",
    "username": "ryan",
    "role": "user"
  }
}
```

---

## GET /api/auth/me

### Response

```json
{
  "id": "uuid",
  "email": "ryan@example.com",
  "username": "ryan",
  "role": "user",
  "status": "active",
  "isFrozen": false
}
```

---

# Dashboard

## GET /api/dashboard

### Response

```json
{
  "balances": [
    { "currency": "BTC", "balance": 0.015 },
    { "currency": "USD", "balance": 1240.0 },
    { "currency": "EUR", "balance": 320.0 }
  ],
  "rates": {
    "BTC_USD": 70000.0,
    "BTC_EUR": 64500.0,
    "USD_EUR": 0.92
  },
  "priceHistory": [
    {
      "date": "2026-03-01",
      "usd": 68000.0,
      "eur": 62500.0
    }
  ],
  "recentTransactions": [
    {
      "id": "uuid",
      "type": "transfer",
      "status": "completed",
      "currency": "USD",
      "amount": 50.0,
      "direction": "debit",
      "description": "Design bounty bonus",
      "counterpartyUsername": "miles",
      "createdAt": "2026-03-31T18:00:00Z"
    }
  ]
}
```

---

# Users

## GET /api/users/search?q=

### Response

```json
[
  {
    "id": "uuid",
    "username": "miles",
    "email": "miles@example.com"
  }
]
```

---

# Payments

## POST /api/payments/send

### Request

```json
{
  "recipientUserId": "uuid",
  "currency": "USD",
  "amount": 50.0,
  "description": "Design bounty bonus"
}
```

### Response

```json
{
  "success": true,
  "referenceGroupId": "uuid"
}
```

---

## GET /api/payments/history

### Response

```json
[
  {
    "id": "uuid",
    "type": "transfer",
    "status": "completed",
    "currency": "USD",
    "amount": 50.0,
    "direction": "debit",
    "description": "Design bounty bonus",
    "counterpartyUsername": "miles",
    "createdAt": "2026-03-31T18:00:00Z"
  }
]
```

---

# Conversions

## POST /api/conversions

### Request

```json
{
  "fromCurrency": "USD",
  "toCurrency": "BTC",
  "amount": 100.0
}
```

### Response

```json
{
  "success": true,
  "referenceGroupId": "uuid",
  "rate": 70000.0,
  "fromAmount": 100.0,
  "toAmount": 0.00142857
}
```

---

# Workspaces

## GET /api/workspaces

### Response

```json
[
  {
    "id": "uuid",
    "name": "Staxs Core",
    "memberRole": "owner"
  }
]
```

---

## POST /api/workspaces

### Request

```json
{
  "name": "Staxs Core"
}
```

### Response

```json
{
  "id": "uuid",
  "name": "Staxs Core"
}
```

---

# Bounties

## GET /api/workspaces/{workspaceId}/bounties

### Response

```json
[
  {
    "id": "uuid",
    "title": "Fix wallet dashboard polish",
    "description": "Refine cards and transaction table",
    "rewardCurrency": "USD",
    "rewardAmount": 125.0,
    "status": "open",
    "assigneeUserId": "uuid",
    "assigneeUsername": "miles"
  }
]
```

---

## POST /api/workspaces/{workspaceId}/bounties

### Request

```json
{
  "title": "Fix wallet dashboard polish",
  "description": "Refine cards and transaction table",
  "rewardCurrency": "USD",
  "rewardAmount": 125.0,
  "assigneeUserId": "uuid"
}
```

### Response

```json
{
  "id": "uuid",
  "status": "open"
}
```

---

## POST /api/bounties/{bountyId}/fund

### Response

```json
{
  "success": true,
  "status": "funded"
}
```

---

## POST /api/bounties/{bountyId}/release

### Response

```json
{
  "success": true,
  "status": "paid",
  "referenceGroupId": "uuid"
}
```

---

# Bitcoin Prices & Market Data

## GET /api/prices/current

Get current Bitcoin prices in USD and EUR.

### Response

```json
{
  "USD": 70000.0,
  "EUR": 64400.0
}
```

---

## GET /api/prices/history

Get Bitcoin price history for charts with customizable time periods and currencies.

### Parameters
- `coinId` (optional): Default "bitcoin"  
- `vsCurrency` (optional): "usd" or "eur", default "usd"
- `days` (optional): 1-365, default 7

### Examples
- `/api/prices/history?vsCurrency=usd&days=30` - 30-day USD chart
- `/api/prices/history?vsCurrency=eur&days=90` - 90-day EUR chart  
- `/api/prices/history?vsCurrency=usd&days=365` - 1-year USD chart

### Response

```json
[
  {
    "timestamp": "2026-03-02T04:02:42.203536Z",
    "price": 71176.75
  },
  {
    "timestamp": "2026-03-03T04:02:42.203536Z", 
    "price": 67486.35
  }
]
```

---

## POST /api/prices/cache-history

Cache price history data for faster retrieval (admin/background operation).

### Parameters
- `coinId` (optional): Default "bitcoin"
- `vsCurrency` (optional): "usd" or "eur", default "usd"  
- `days` (optional): 1-365, default 7

### Response

```json
{
  "message": "Price history caching initiated"
}
```

---

# Legacy Rates (Deprecated - Use /prices endpoints)

## GET /api/rates/current

### Response

```json
{
  "BTC_USD": 70000.0,
  "BTC_EUR": 64500.0,
  "USD_EUR": 0.92
}
```

---

# Admin

## POST /api/admin/topups

Admin-only endpoint to credit a user's account.

### Request

```json
{
  "userId": "uuid",
  "currency": "USD",
  "amount": 500.0,
  "description": "Sandbox funding"
}
```

### Response

```json
{
  "success": true,
  "transactionId": "uuid",
  "newBalance": 1500.0
}
```

---

## POST /api/admin/users/{userId}/ban

Admin can ban a user. Banned users cannot log in.

### Response

```json
{
  "success": true,
  "message": "User ryan has been banned successfully"
}
```

---

## POST /api/admin/users/{userId}/freeze

Admin can freeze an account. Frozen accounts cannot make transactions but can receive them.

### Response

```json
{
  "success": true,
  "message": "User ryan has been frozen successfully"
}
```

---

## POST /api/admin/users/{userId}/unfreeze

Admin can unfreeze a previously frozen account.

### Response

```json
{
  "success": true,
  "message": "User ryan has been unfrozen successfully"
}
```

