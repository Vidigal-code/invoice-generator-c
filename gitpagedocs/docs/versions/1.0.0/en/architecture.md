# Architecture

## Overview

```text
Browser ──► nginx (Angular frontend) ──/api──► ASP.NET Core API ──► SQL Server
```

Three containers: frontend, API and database. nginx serves the Angular application and forwards `/api` to the API, so everything stays on the same origin.

## Backend

One API project (`backend/src/InvoiceGenerator.Api`) and one test project (`backend/tests/InvoiceGenerator.Api.Tests`), on .NET 10.

| Folder | Content | Depends on |
|--------|---------|------------|
| `Domain` | Entities, wallet rules, debt calculation, agreement plan, FEBRABAN boleto | nothing |
| `Application` | Use cases (services), input and output models, audit | `Domain`, `DbContext` |
| `Infrastructure` | EF Core (mappings, migrations, initial data), PDF, clock | `Domain` |
| `Api` | Controllers, authentication, error handling, security headers | `Application` |

### Domain modules

| Module | Input | Output |
|--------|-------|--------|
| `DebtCalculator` | installments, rules, reference date | debt with calculation memory |
| `AgreementPlanner` | debt, rules, installments, first due date | agreement plan or rule violation |
| `FebrabanBoleto` | issuer, our number, due date, amount | barcode and digitable line |
| `InterleavedTwoOfFive` | digits | bar widths |

They are pure functions: no database, no HTTP, no clock. The date is always a parameter.

### Decisions

- **No repository layer.** Services use the EF Core `DbContext`, which already is a unit of work and a repository. Integration tests run over a real in-memory database, so there is no need to replace it.
- **One write per use case.** Each operation calls `SaveChanges` once; agreement, installments, boletos and audit are stored together or not at all.
- **Concurrency handled by the database.** A filtered unique index guarantees one active agreement per contract. The violation is returned as a conflict (409).
- **Rules in configuration.** The wallet catalog is loaded and validated at startup.
- **Amounts computed on the server.** The client sends conditions only; amounts are never accepted from the request.
- **Derived boleto.** Barcode and PDF are produced from the stored boleto, with no file storage.
- **Business clock.** Due dates use `DateOnly` in the configured time zone; instants are stored in UTC.

## Data model

```text
User 1───* Contract 1───* Installment
              │
              └──* Agreement 1───* AgreementItem   (calculation memory)
                       │
                       └──* Billet

AuditLog (independent; references entity and user by identifier)
```

| Table | Purpose |
|-------|---------|
| `Users` | Portal access; `User` or `Admin` role. |
| `Contracts` | Debtor contract in the wallet; may have a holder user. |
| `Installments` | Contract installments: open, paid or renegotiated. |
| `Agreements` | Agreement with totals, percentages and the rules version applied. |
| `AgreementItems` | Snapshot of the calculation of each original installment. |
| `Billets` | Boleto of each agreement installment; the identifier is the *nosso número*. |
| `AuditLogs` | Who did what, when and from where. |

Monetary values use `decimal(18,2)`; statuses are stored as text.

## Frontend

Angular application with standalone components. See the *Frontend* page.

## Technologies

| Layer | Technology |
|-------|------------|
| API | ASP.NET Core (.NET 10), EF Core, QuestPDF, OpenAPI |
| Database | SQL Server 2022 |
| Frontend | Angular, Angular Material, nginx |
| Tests | xUnit v3, `WebApplicationFactory`, in-memory SQLite; Karma/Jasmine |
| Quality | .NET analyzers with warnings as errors, SonarQube |
| Runtime | Docker Compose |
