# Technical scope — Collection wallet

Scope document for a team of **7 full-stack developers** who own the digital channels of the debt-collection company. It turns the business scope into technical decisions, delivery slices and acceptance criteria.

## 1. Problem

The collection wallet must be available in the digital channels. Today, for this wallet, a debtor (or an operator) has no way to check the updated debt, negotiate an agreement and get the boleto. Negotiation depends on manual service, with no traceability of the amount charged.

## 2. Solution

A web portal and an API covering the whole flow:

1. **Calculate the debt** from the contract's open installments, applying the wallet rules.
2. **Generate the agreement**: simulate conditions (installments, amounts, due dates), validate them against the wallet rules and register the agreement linked to the contract and the customer.
3. **Issue boletos** as PDF, one per agreement installment, following the FEBRABAN standard.

Importing contracts and installments is **out of scope**: the data already exists in the database. For demonstration, the application creates fictitious contracts.

## 3. User stories

| # | As a | I want to | So that |
|---|------|-----------|---------|
| 1 | debtor | see my contracts in the wallet | I know what I can negotiate |
| 2 | debtor | see the updated debt, installment by installment | I understand where each amount comes from |
| 3 | debtor | simulate instalment plans and dates | I can pick the condition that fits my budget |
| 4 | debtor | formalize the simulated agreement | I settle the debt |
| 5 | debtor | download the boleto PDF and copy the digitable line | I can pay at my bank |
| 6 | debtor | check my agreements and boletos later | I can pay the next installments |
| 7 | administrator | create and adjust contracts and set their holder | the right debtor gets access |
| 8 | administrator | read the audit trail | I know who did what and when |
| 9 | administrator | manage users and roles | I control access |
| 10 | business area | change penalty, interest, discounts and limits without a release | we can react to wallet changes |

## 4. Functional requirements

### 4.1 Debt calculation

- Only installments with **open** status are considered.
- Formula per installment (detailed in *Business rules*): fixed penalty + simple pro rata interest per day overdue.
- Returns the **calculation memory**: per installment, principal, days overdue, penalty, interest and total; plus the rules version used.
- Totals are always the sum of the rounded installments — what the user sees is what is charged.

### 4.2 Agreement generation

- Conditions: number of installments and first due date; the others are due monthly.
- Wallet validations: installment limit, minimum installment, first-due-date window, contract eligible and without an active agreement.
- Discount on charges by instalment tier.
- Simulation stores nothing. Formalization **recalculates everything on the server**; the client never sends amounts, only the total it saw, so a stale simulation is detected.
- The agreement keeps a snapshot of the calculation (items per original installment, percentages, rules version).

### 4.3 Boleto issuance

- One boleto per agreement installment, with a 44-position barcode, a 47-digit digitable line and an ITF‑25 code.
- PDF with payer receipt and compensation slip, reflecting beneficiary, payer, contract, agreement, installment, due date and amount.
- The PDF is generated on demand from persisted data, so it is always consistent with the agreement.

## 5. Non-functional requirements

| Topic | Decision |
|-------|----------|
| Security | Session in an `HttpOnly`/`SameSite=Strict` cookie; authentication required by default; `User` and `Admin` roles; a debtor only sees their own contracts (others answer 404). |
| Traceability | Audit trail written in the same transaction as the operation; agreement with immutable calculation memory. |
| Consistency | One transaction per use case; a unique index prevents two active agreements on the same contract, even under concurrent requests. |
| Configuration | Wallet rules, limits and beneficiary data in configuration validated at startup; secrets only in environment variables. |
| Errors | *Problem Details* responses (RFC 9457); business messages in Portuguese; no internal details. |
| Performance | Paginated lists (100 items at most); read queries without tracking; per-client rate limiting. |
| Observability | Structured logs (JSON in production), `traceId` in error responses, `/health` endpoint checking the database. |
| Quality | Unit and integration tests; static analysis with warnings as errors; SonarQube. |

## 6. Implementation decisions

- **Backend**: ASP.NET Core on .NET 10 (LTS), a single API project organized into `Domain`, `Application`, `Infrastructure` and `Api`.
- **Persistence**: SQL Server with EF Core and migrations. Application services use the `DbContext` directly; there is no repository layer, since it would only repeat what EF Core already provides.
- **Pure domain**: debt calculation, agreement plan and FEBRABAN boleto are functions with no database or HTTP dependency, testable in isolation.
- **Rules per wallet**: `Wallets:<wallet>` catalog in configuration. Adding another wallet means adding an entry and an enum value.
- **PDF**: QuestPDF, with the barcode drawn as SVG.
- **Frontend**: Angular with standalone components, served by nginx, which also forwards `/api` to the API (same origin, no CORS).
- **Infrastructure**: Docker Compose with SQL Server, API and frontend.

Queue, distributed cache, object storage and search engine are **not needed** for this scope and were left out. They should be reconsidered when volume or a requirement justifies them.

## 7. Testing decisions

- **Unit (domain)**: debt calculation, agreement plan, amount splitting, CPF/CNPJ, barcode and digitable line — including a public reference boleto and the due-factor rollover on 2025‑02‑22.
- **Integration (API)**: the real application over an in-memory database and a fixed clock, covering the full flow, validations, conflicts, access control and PDF delivery.
- Tests check behaviour through public interfaces (HTTP and domain functions), not internal details.

## 8. Team organization (7 people)

Work is split into **vertical slices**: each slice delivers database, API, screen and tests for one capability and can be demonstrated when done.

| Track | People | Responsibility |
|-------|--------|----------------|
| Technical lead | 1 | Architecture, code review, API contracts, support to the tracks. Also develops. |
| Debt | 2 | Wallet rules, calculation, calculation memory, debt screen. |
| Agreement | 2 | Simulation, formalization, concurrency, audit, negotiation and history screens. |
| Boleto and platform | 2 | FEBRABAN standard, PDF, viewer; authentication, administration, pipeline and environments. |

Ceremonies: weekly planning, 15-minute daily meeting, review with the business area at the end of each week. All code goes through a pull request reviewed by another person.

## 9. Delivery slices

| # | Slice | Blocked by | Acceptance criterion |
|---|-------|------------|----------------------|
| 1 | Skeleton: API, database, login and pipeline | — | User signs in to the portal; `/health` answers; tests run in the pipeline. |
| 2 | Wallet contracts with access control | 1 | A debtor lists only their own contracts; an administrator sees all. |
| 3 | Wallet rules and debt calculation | 2 | Debt matches the case spreadsheet agreed with the business; calculation memory visible. |
| 4 | Agreement simulation | 3 | Wallet limits and discounts applied; violations explained to the user. |
| 5 | Agreement formalization | 4 | Agreement linked to contract and customer; second formalization refused; event audited. |
| 6 | FEBRABAN boleto (barcode and digitable line) | — | Reference vectors match digit by digit. |
| 7 | Boleto PDF and viewer | 5, 6 | PDF opens in the portal with agreement and debtor data; digitable line can be copied. |
| 8 | Administration: contracts, users and audit | 2 | Administrator creates a contract, sets its holder and reads the trail. |
| 9 | Hardening: rate limits, headers, logs, SonarQube | 1 | Quality gate passed; no open vulnerabilities. |
| 10 | Acceptance and deployment | 7, 8, 9 | Acceptance script approved by the business; reproducible deployment. |

Slices 6, 8 and 9 run in parallel with the others.

## 10. Estimated schedule

Estimate for the team of 7, in three weeks:

| Week | Deliveries |
|------|------------|
| 1 | Slices 1, 2, 3 and 6 |
| 2 | Slices 4, 5, 7 and 8 |
| 3 | Slices 9 and 10, acceptance fixes |

The estimate assumes wallet rules already defined by the business and contract data available.

## 11. Out of scope

- Importing contracts and installments.
- Registering the boleto with the bank and remittance/return files (CNAB).
- Payment settlement and reconciliation.
- Pix, card and other payment methods.
- E-mail, SMS or WhatsApp notifications.
- Other wallets (the structure already allows adding them).

## 12. Risks

| Risk | Mitigation |
|------|------------|
| Wallet rules change during the project | Rules in configuration, with the version recorded in each agreement. |
| Cent differences between screens and boletos | Rounding per installment and the difference kept in the first one; tests covering the cases. |
| Two agreements for the same contract | Unique index in the database, in addition to the application check. |
| Boleto outside the standard | Reference vectors in the tests; acceptance with the bank before registering real boletos. |
| Fictitious beneficiary data | Bank `999`, agency and account are for demonstration and must be replaced in configuration before real use. |

## 13. Definition of done

- Slice acceptance criteria met and demonstrated.
- Unit and integration tests passing in the pipeline.
- Build without warnings; SonarQube quality gate passed.
- No secrets in the code; configuration documented.
- Documentation updated in Portuguese, English and Spanish.
