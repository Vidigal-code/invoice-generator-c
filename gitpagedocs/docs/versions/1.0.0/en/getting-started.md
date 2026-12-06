# Getting started

**Invoice Generator** is the negotiation portal for the collection wallet. It covers three capabilities:

1. **Debt calculation** from the contract's open installments.
2. **Agreement generation**, with simulation and validation against the wallet rules.
3. **Boleto issuance** as PDF, one per agreement installment.

## Run with Docker

```bash
cp .env.example .env        # set DB_PASSWORD and ADMIN_PASSWORD
docker compose up -d --build
```

| Address | What |
|---------|------|
| http://localhost:8081 | Portal |
| http://localhost:5283/health | API health |

Sign in with `ADMIN_USERNAME` and `ADMIN_PASSWORD`. The application creates four demonstration contracts (`CT-2026-0001` to `CT-2026-0004`) with overdue and upcoming installments.

## Flow in the portal

1. **Calcular dívida** on an active contract: totals and per-installment calculation memory.
2. **Simular** the agreement by choosing installments and first due date.
3. **Formalizar acordo**: the contract becomes negotiated and the boletos are created.
4. **Ver boleto** as PDF or copy the digitable line.

Formalized agreements stay listed under **Histórico de acordos**, with the calculation memory and the boletos.

## Roles

| Role | Can |
|------|-----|
| `User` | See and negotiate the contracts they hold |
| `Admin` | See every contract, create and cancel contracts, manage users and read the audit trail |

A user registered through the portal starts with no contracts; the administrator sets the holder of each contract.

## Next pages

- **Technical scope**: the scope document for the team.
- **Business rules**: formulas and validations.
- **Architecture** and **API reference**: how the solution is built.
- **Deployment and configuration**: variables and production notes.
