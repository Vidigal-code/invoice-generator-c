# Invoice Generator — Collection wallet

[🇧🇷 Português](README.md) · 🇺🇸 English

Debt negotiation portal for the collection wallet: it calculates the debt from open installments, generates the agreement and issues the boletos as PDF.

## The challenge and where each item lives

| Deliverable | Where |
|-------------|-------|
| **Technical scope** for the team of 7 developers | [Technical scope](gitpagedocs/docs/versions/1.0.0/en/technical-scope.md) |
| **Solution in C#** | [`backend/`](backend/README.md) |
| Collection wallet implemented | Rules under `Wallets:Standard` ([business rules](gitpagedocs/docs/versions/1.0.0/en/business-rules.md)) |
| Debt calculation based on open installments | `Domain/Debt/DebtCalculator.cs` · `GET /api/contracts/{id}/debt` |
| Agreement generation module | `Domain/Agreements/AgreementPlanner.cs` · `POST /api/agreements` |
| PDF boletos linked to agreements | `Domain/Billets` · `Infrastructure/Pdf` · `GET /api/billets/{id}/pdf` |
| Front end for visualization | [`frontend/`](frontend/README.md) |

Importing contracts and installments is not part of the scope; the application creates demonstration contracts.

## How to run

Prerequisite: Docker.

```bash
cp .env.example .env        # set DB_PASSWORD and ADMIN_PASSWORD
docker compose up -d --build
```

| Address | What |
|---------|------|
| http://localhost:8081 | Portal |
| http://localhost:5283/health | API health |

Sign in with the user and password set in `ADMIN_USERNAME` and `ADMIN_PASSWORD`. Passwords need 8 or more characters, with upper case, lower case, digit and special character.

### Demonstration script

1. On the **Carteira de cobrança** screen, pick a `CT-2026-…` contract and click **Calcular dívida**: totals and the per-installment calculation memory appear.
2. Choose the number of installments and the first due date and click **Simular**.
3. Click **Formalizar acordo**: the agreement is registered and the boletos are created.
4. Click **Ver boleto** to open the PDF or copy the digitable line.
5. Under **Histórico de acordos**, reopen the agreement; under **Administração**, see contracts, users and the audit trail.

## Wallet rules

| Rule | Value |
|------|-------|
| Penalty | 2% of the overdue installment principal |
| Interest | 1% per month, simple, pro rata per day |
| Discount on charges | single payment 50% · up to 6 installments 20% · up to 12 installments 0% |
| Agreement installments | up to 12, at least R$ 50.00 each |
| First due date | within 10 days |

Everything is configurable without code changes. Details in [business rules](gitpagedocs/docs/versions/1.0.0/en/business-rules.md).

## Structure

```text
backend/     ASP.NET Core API (.NET 10), EF Core, SQL Server, tests
frontend/    Angular portal served by nginx
gitpagedocs/ Documentation (Portuguese and English)
```

## Development

Backend (.NET 10 SDK and a reachable SQL Server):

```bash
cd backend
dotnet user-secrets --project src/InvoiceGenerator.Api set "ConnectionStrings:Default" "<connection>"
dotnet user-secrets --project src/InvoiceGenerator.Api set "Seed:Admin:Username" "admin"
dotnet user-secrets --project src/InvoiceGenerator.Api set "Seed:Admin:Email" "admin@example.com"
dotnet user-secrets --project src/InvoiceGenerator.Api set "Seed:Admin:Password" "<strong password>"
dotnet run --project src/InvoiceGenerator.Api     # http://localhost:5283 · /swagger
dotnet test
```

Frontend (Node.js 22):

```bash
cd frontend
npm ci
npm start      # http://localhost:4200, with /api forwarded to the local API
npm test
```

## Quality

- Backend: 92 tests (unit and integration), build without warnings.
- Frontend: 28 tests (services, interceptor, guards and dashboard flow).
- SonarQube (backend and frontend): quality gate passed, no open bugs, vulnerabilities or code smells; 93% coverage on the backend.

## Documentation

| Page | Content |
|------|---------|
| [Technical scope](gitpagedocs/docs/versions/1.0.0/en/technical-scope.md) | Problem, requirements, decisions, team, slices and schedule |
| [Business rules](gitpagedocs/docs/versions/1.0.0/en/business-rules.md) | Debt formula, agreement and boleto |
| [Architecture](gitpagedocs/docs/versions/1.0.0/en/architecture.md) | Structure, decisions and data model |
| [API reference](gitpagedocs/docs/versions/1.0.0/en/api-reference.md) | Routes, examples and errors |
| [Frontend](gitpagedocs/docs/versions/1.0.0/en/frontend.md) | Portal screens and structure |
| [Security and quality](gitpagedocs/docs/versions/1.0.0/en/security-and-quality.md) | Session, authorization, audit and tests |
| [Deployment](gitpagedocs/docs/versions/1.0.0/en/deployment.md) | Docker Compose, variables and production |

Site: https://vidigal-code.github.io/invoice-generator-c/

## Notes

- The boleto beneficiary data (bank `999`) is fictitious. The boleto follows the FEBRABAN layout but is not registered with a bank.
- The PDF is generated with QuestPDF under the Community license; check its terms before commercial use.
