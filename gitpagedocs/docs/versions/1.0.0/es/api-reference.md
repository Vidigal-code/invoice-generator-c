# Referencia de la API

Base: `/api`. Formato JSON en *camelCase*; enumeraciones como texto; fechas `yyyy-MM-dd`; instantes en UTC (ISO 8601).

En desarrollo, la especificación OpenAPI está en `/openapi/v1.json` y la interfaz interactiva en `/swagger`.

## Autenticación

La sesión se mantiene en una cookie `HttpOnly`. Todas las rutas exigen sesión, excepto login, registro y `/health`.

| Método | Ruta | Descripción | Respuestas |
|--------|------|-------------|------------|
| POST | `/api/auth/login` | Ingresa con correo o usuario y contraseña | 200, 401 |
| POST | `/api/auth/register` | Registra un usuario del portal | 201, 400, 409 |
| POST | `/api/auth/logout` | Cierra la sesión | 204 |
| GET | `/api/auth/me` | Usuario de la sesión | 200, 401 |

```json
POST /api/auth/login
{ "email": "admin", "password": "********" }

200
{ "id": "…", "username": "admin", "email": "admin@example.com", "role": "Admin" }
```

## Contratos

| Método | Ruta | Perfil | Descripción |
|--------|------|--------|-------------|
| GET | `/api/contracts?search=&status=&page=&pageSize=` | cualquiera | Lista los contratos visibles para el usuario |
| GET | `/api/contracts/{id}` | cualquiera | Contrato y cuotas |
| GET | `/api/contracts/{id}/debt` | cualquiera | Deuda actualizada y condiciones de negociación |
| GET | `/api/contracts/{id}/history` | Admin | Registro de auditoría del contrato |
| POST | `/api/contracts` | Admin | Registra un contrato con cuotas mensuales iguales |
| PUT | `/api/contracts/{id}` | Admin | Cambia número, deudor, documento y titular |
| DELETE | `/api/contracts/{id}` | Admin | Cancela el contrato |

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

## Acuerdos

| Método | Ruta | Descripción | Respuestas |
|--------|------|-------------|------------|
| POST | `/api/agreements/simulation` | Simula sin guardar | 200, 404, 422 |
| POST | `/api/agreements` | Formaliza el acuerdo | 201, 404, 409, 422 |
| GET | `/api/agreements?page=&pageSize=` | Lista los acuerdos visibles | 200 |
| GET | `/api/agreements/{id}` | Acuerdo, memoria de cálculo y boletos | 200, 404 |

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

`expectedTotalAmount` es opcional. Cuando se envía y difiere del total recalculado, la respuesta es 409.

## Boletos

| Método | Ruta | Descripción | Respuestas |
|--------|------|-------------|------------|
| GET | `/api/billets/{id}/pdf` | Boleto en PDF (`application/pdf`) | 200, 404, 422 |

## Administración

| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/api/admin/users?search=&page=&pageSize=` | Lista usuarios |
| PUT | `/api/admin/users/{id}` | Cambia usuario, correo, perfil y situación |
| POST | `/api/admin/users/{id}/reset-password` | Define una nueva contraseña |
| GET | `/api/admin/audit-logs?entityName=&entityId=&action=&page=&pageSize=` | Registro de auditoría |

Todas exigen el perfil `Admin`.

## Paginación

`page` comienza en 1; `pageSize` va de 1 a 100.

```json
{ "items": [ … ], "total": 42, "page": 1, "pageSize": 20 }
```

## Errores

Estándar *Problem Details* (RFC 9457), `application/problem+json`. El campo `detail` trae el mensaje de negocio en portugués:

```json
{
  "title": "Unprocessable Entity",
  "status": 422,
  "detail": "O contrato não está apto à negociação.",
  "traceId": "00-…"
}
```

| Código | Significado |
|--------|-------------|
| 400 | Entrada inválida; `errors` trae los mensajes por campo |
| 401 | Sin sesión o credenciales inválidas |
| 403 | Perfil sin permiso |
| 404 | Recurso inexistente o fuera del alcance del usuario |
| 409 | Conflicto: duplicidad, acuerdo ya activo o simulación desactualizada |
| 422 | Regla de negocio violada |
| 429 | Límite de solicitudes excedido |

## Salud

`GET /health` responde 200 cuando la API alcanza la base de datos.
