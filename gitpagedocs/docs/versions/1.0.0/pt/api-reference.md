# Referência da API

Base: `/api`. Formato JSON em *camelCase*; enumerações como texto; datas `yyyy-MM-dd`; instantes em UTC (ISO 8601).

Em desenvolvimento, a especificação OpenAPI fica em `/openapi/v1.json` e a interface interativa em `/swagger`.

## Autenticação

A sessão é mantida em cookie `HttpOnly`. Todas as rotas exigem sessão, exceto login, cadastro e `/health`.

| Método | Rota | Descrição | Respostas |
|--------|------|-----------|-----------|
| POST | `/api/auth/login` | Entra com e‑mail ou usuário e senha | 200, 401 |
| POST | `/api/auth/register` | Cadastra usuário do portal | 201, 400, 409 |
| POST | `/api/auth/logout` | Encerra a sessão | 204 |
| GET | `/api/auth/me` | Usuário da sessão | 200, 401 |

```json
POST /api/auth/login
{ "email": "admin", "password": "********" }

200
{ "id": "…", "username": "admin", "email": "admin@example.com", "role": "Admin" }
```

## Contratos

| Método | Rota | Perfil | Descrição |
|--------|------|--------|-----------|
| GET | `/api/contracts?search=&status=&page=&pageSize=` | qualquer | Lista contratos visíveis ao usuário |
| GET | `/api/contracts/{id}` | qualquer | Contrato e parcelas |
| GET | `/api/contracts/{id}/debt` | qualquer | Dívida atualizada e condições de negociação |
| GET | `/api/contracts/{id}/history` | Admin | Trilha de auditoria do contrato |
| POST | `/api/contracts` | Admin | Cadastra contrato com parcelas mensais iguais |
| PUT | `/api/contracts/{id}` | Admin | Altera número, devedor, documento e titular |
| DELETE | `/api/contracts/{id}` | Admin | Cancela o contrato |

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

## Acordos

| Método | Rota | Descrição | Respostas |
|--------|------|-----------|-----------|
| POST | `/api/agreements/simulation` | Simula sem gravar | 200, 404, 422 |
| POST | `/api/agreements` | Formaliza o acordo | 201, 404, 409, 422 |
| GET | `/api/agreements?page=&pageSize=` | Lista acordos visíveis | 200 |
| GET | `/api/agreements/{id}` | Acordo, memória de cálculo e boletos | 200, 404 |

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

`expectedTotalAmount` é opcional. Quando enviado e diferente do total recalculado, a resposta é 409.

## Boletos

| Método | Rota | Descrição | Respostas |
|--------|------|-----------|-----------|
| GET | `/api/billets/{id}/pdf` | Boleto em PDF (`application/pdf`) | 200, 404, 422 |

## Administração

| Método | Rota | Descrição |
|--------|------|-----------|
| GET | `/api/admin/users?search=&page=&pageSize=` | Lista usuários |
| PUT | `/api/admin/users/{id}` | Altera usuário, e‑mail, perfil e situação |
| POST | `/api/admin/users/{id}/reset-password` | Define nova senha |
| GET | `/api/admin/audit-logs?entityName=&entityId=&action=&page=&pageSize=` | Trilha de auditoria |

Todas exigem o perfil `Admin`.

## Paginação

`page` começa em 1; `pageSize` vai de 1 a 100.

```json
{ "items": [ … ], "total": 42, "page": 1, "pageSize": 20 }
```

## Erros

Padrão *Problem Details* (RFC 9457), `application/problem+json`:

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
| 400 | Entrada inválida; `errors` traz as mensagens por campo |
| 401 | Sem sessão ou credenciais inválidas |
| 403 | Perfil sem permissão |
| 404 | Recurso inexistente ou fora do alcance do usuário |
| 409 | Conflito: duplicidade, acordo já ativo ou simulação desatualizada |
| 422 | Regra de negócio violada |
| 429 | Limite de requisições excedido |

## Saúde

`GET /health` responde 200 quando a API alcança o banco.
