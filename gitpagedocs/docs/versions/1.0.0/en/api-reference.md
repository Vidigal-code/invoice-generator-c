# API reference

Base: `/api`. JSON in camelCase; enumerations as text; dates as `yyyy-MM-dd`; instants in UTC (ISO 8601).

In development, the OpenAPI document is at `/openapi/v1.json` and the interactive UI at `/swagger`.

## Authentication

The session is kept in an `HttpOnly` cookie. Every route requires a session, except login, registration and `/health`.

| Method | Route | Description | Responses |
|--------|-------|-------------|-----------|
| POST | `/api/auth/login` | Signs in with e-mail or username and password | 200, 401 |
| POST | `/api/auth/register` | Registers a portal user | 201, 400, 409 |
| POST | `/api/auth/logout` | Ends the session | 204 |
| GET | `/api/auth/me` | Session user | 200, 401 |

```json
POST /api/auth/login
{ "email": "admin", "password": "********" }

200
{ "id": "…", "username": "admin", "email": "admin@example.com", "role": "Admin" }
```

## Contracts

| Method | Route | Role | Description |
|--------|-------|------|-------------|
| GET | `/api/contracts?search=&status=&page=&pageSize=` | any | Lists contracts visible to the user |
| GET | `/api/contracts/{id}` | any | Contract and installments |
| GET | `/api/contracts/{id}/debt` | any | Updated debt and negotiation terms |
| GET | `/api/contracts/{id}/history` | Admin | Contract audit trail |
| POST | `/api/contracts` | Admin | Creates a contract with equal monthly installments |
| PUT | `/api/contracts/{id}` | Admin | Changes number, debtor, document and holder |
| DELETE | `/api/contracts/{id}` | Admin | Cancels the contract |

```json
GET /api/contracts/{id}/debt

{
  "contractNumber": "CT-2026-0001",
  "debtorName": "Ana Souza Lima",
  "portfolio": "Standard",
  "referenceDate": "2026-06-15",
  "rulesVersion": "2026.1",
  "penaltyPercent": 2,
  "monthlyInterestPercent": 1,
  "principalAmount": 2000.00,
  "penaltyAmount": 20.00,
  "interestAmount": 10.00,
  "totalAmount": 2030.00,
  "installments": [
    { "number": 1, "dueDate": "2026-05-16", "principal": 1000.00, "daysOverdue": 30, "penalty": 20.00, "interest": 10.00, "total": 1030.00 }
  ],
  "terms": {
    "maxInstallments": 12,
    "minInstallmentAmount": 50,
    "minFirstDueDate": "2026-06-15",
    "maxFirstDueDate": "2026-06-25",
    "discountTiers": [ { "maxInstallments": 1, "chargesDiscountPercent": 50 } ]
  }
}
```

## Agreements

| Method | Route | Description | Responses |
|--------|-------|-------------|-----------|
| POST | `/api/agreements/simulation` | Simulates without storing | 200, 404, 422 |
| POST | `/api/agreements` | Formalizes the agreement | 201, 404, 409, 422 |
| GET | `/api/agreements?page=&pageSize=` | Lists visible agreements | 200 |
| GET | `/api/agreements/{id}` | Agreement, calculation memory and boletos | 200, 404 |

```json
POST /api/agreements
{
  "contractId": "…",
  "installmentsCount": 3,
  "firstDueDate": "2026-06-20",
  "expectedTotalAmount": 2024.00
}

201
{
  "id": "…",
  "contractNumber": "CT-2026-0001",
  "status": "Active",
  "principalAmount": 2000.00,
  "penaltyAmount": 20.00,
  "interestAmount": 10.00,
  "discountAmount": 6.00,
  "totalAmount": 2024.00,
  "items": [ … ],
  "billets": [
    { "id": 1, "number": 1, "dueDate": "2026-06-20", "amount": 674.68, "status": "Pending",
      "digitableLine": "99990.00111 70000.000003 01001.234507 1 14830000067468" }
  ]
}
```

`expectedTotalAmount` is optional. When sent and different from the recalculated total, the response is 409.

## Boletos

| Method | Route | Description | Responses |
|--------|-------|-------------|-----------|
| GET | `/api/billets/{id}/pdf` | Boleto as PDF (`application/pdf`) | 200, 404, 422 |

## Administration

| Method | Route | Description |
|--------|-------|-------------|
| GET | `/api/admin/users?search=&page=&pageSize=` | Lists users |
| PUT | `/api/admin/users/{id}` | Changes username, e-mail, role and status |
| POST | `/api/admin/users/{id}/reset-password` | Sets a new password |
| GET | `/api/admin/audit-logs?entityName=&entityId=&action=&page=&pageSize=` | Audit trail |

All of them require the `Admin` role.

## Pagination

`page` starts at 1; `pageSize` goes from 1 to 100.

```json
{ "items": [ … ], "total": 42, "page": 1, "pageSize": 20 }
```

## Errors

*Problem Details* (RFC 9457), `application/problem+json`:

```json
{
  "title": "Unprocessable Entity",
  "status": 422,
  "detail": "O contrato não está apto à negociação.",
  "traceId": "00-…"
}
```

| Code | Meaning |
|------|---------|
| 400 | Invalid input; `errors` carries the messages per field |
| 401 | No session or invalid credentials |
| 403 | Role without permission |
| 404 | Resource does not exist or is outside the user's reach |
| 409 | Conflict: duplicate, agreement already active or stale simulation |
| 422 | Business rule violated |
| 429 | Rate limit exceeded |

## Health

`GET /health` answers 200 when the API reaches the database.
