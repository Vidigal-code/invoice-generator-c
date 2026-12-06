# Business rules

Rules of the collection wallet applied by the API. All parameters live under `Wallets:Standard` in `appsettings.json` and can be overridden by environment variables.

## Wallet parameters

| Parameter | Default | Key |
|-----------|---------|-----|
| Rules version | `2026.1` | `RulesVersion` |
| Late penalty | 2% of principal | `PenaltyPercent` |
| Default interest | 1% per month, simple, pro rata per day | `MonthlyInterestPercent` |
| Maximum agreement installments | 12 | `MaxInstallments` |
| Minimum installment | R$ 50.00 | `MinInstallmentAmount` |
| First due date window | up to 10 days | `MaxDaysToFirstDueDate` |
| Discount on charges | single payment 50%; up to 6 installments 20%; up to 12 installments 0% | `DiscountTiers` |

Configuration is validated at startup: the application does not start with inconsistent rules.

## Debt calculation

Only the contract's **open** installments are included. For each one:

```text
days overdue = max(0, reference date − due date)
penalty      = principal × 2%                    (only when overdue)
interest     = principal × 1% ÷ 30 × days overdue
total        = principal + penalty + interest
```

- Penalty and interest are rounded to cents **per installment** (half a cent rounds up).
- The contract debt is the sum of the rounded installments.
- The reference date is the current day in the `America/Sao_Paulo` time zone.

### Example

Installment of R$ 1,000.00, 30 days overdue:

| Component | Calculation | Amount |
|-----------|-------------|--------|
| Principal | — | R$ 1,000.00 |
| Penalty | 1,000.00 × 2% | R$ 20.00 |
| Interest | 1,000.00 × 1% ÷ 30 × 30 | R$ 10.00 |
| **Total** | | **R$ 1,030.00** |

### Traceability

The calculation response carries, for each installment, principal, days overdue, penalty, interest and total, plus the rules version and percentages. When an agreement is formalized, this memory is stored with it and never changes, even if the rules do.

## Agreement

### Conditions

- **Number of installments**: from 1 to the wallet maximum.
- **First due date**: from today to today + 10 days. The others are due on the same day of the following months.

### Amounts

```text
charges  = penalty + interest
discount = charges × tier percentage
total    = principal + charges − discount
```

The total is split into equal installments; the cent difference goes to the first one. The installments always add up to the total.

### Validations

| Rule | Response |
|------|----------|
| Contract does not exist or belongs to another holder | 404 |
| Contract is not active or has no open installments | 422 |
| Installments outside the wallet limit | 422 |
| First due date outside the window | 422 |
| Installment below the minimum | 422 |
| Contract already has an active agreement | 409 |
| Informed total differs from the recalculated total (stale simulation) | 409 |

### Effects of formalization

In a single transaction:

1. The agreement is created, linked to the contract and the debtor.
2. Open installments become **renegotiated** and the contract becomes **negotiated**.
3. One boleto is created for each agreement installment.
4. The event is written to the audit trail.

Cancelling the contract breaks the active agreement and cancels its pending boletos.

## Boleto

### Barcode (44 positions, FEBRABAN)

| Position | Size | Content |
|----------|------|---------|
| 1–3 | 3 | Bank code |
| 4 | 1 | Currency (`9` = real) |
| 5 | 1 | General check digit (modulo 11) |
| 6–9 | 4 | Due factor |
| 10–19 | 10 | Amount in cents |
| 20–44 | 25 | Free field: agency (4) + wallet (2) + our number (11) + account (7) + `0` |

- **Due factor**: days since 1997‑10‑07. After reaching 9999 (2025‑02‑21) it restarts at 1000 on the next day.
- **Digitable line**: 47 digits in five fields, with modulo 10 check digits in the first three.
- **Our number** (*nosso número*): sequential identifier of the boleto.
- The code is drawn in ITF‑25 (interleaved 2 of 5).

### PDF

It contains the payer receipt and the compensation slip with: beneficiary and CNPJ, agency and beneficiary code, payer and CPF/CNPJ, contract number, agreement identifier, installment, due date, amount, our number, instructions, digitable line and barcode.

Cancelled boletos cannot be issued.

> Beneficiary data (bank `999`, agency, account) is for demonstration. The boleto follows the FEBRABAN layout but is not registered with a bank; registration belongs to a later stage.
