# Frontend

Angular 21 portal with standalone components and Angular Material. In production it is served by nginx, which also forwards `/api` to the API. The interface is in Brazilian Portuguese.

## Screens

| Route | Access | Content |
|-------|--------|---------|
| `/` | public | Portal presentation |
| `/login`, `/register` | guest | Sign-in and registration |
| `/dashboard` | authenticated | Wallet flow: contracts, debt, negotiation, agreement and boletos |
| `/admin` | `Admin` | Contracts, users and audit |

### Wallet dashboard

1. **Contratos**: number, wallet, debtor and status; active contracts offer **Calcular dívida**.
2. **Dívida atualizada**: principal, penalty, interest and total; rules applied (reference date, percentages, version); per-installment calculation memory.
3. **Negociação**: number of installments, with the tier discount, and first due date limited to the wallet window. **Simular** shows discount, total and schedule.
4. **Formalizar acordo**: sends the conditions and the simulated total. The response shows the agreement with its boletos.
5. **Boletos**: digitable line with a copy button and **Ver boleto**, which opens the PDF on the page, with download and open-in-new-tab options.
6. **Histórico de acordos**: reopens any agreement with its calculation memory and boletos.

### Administration

- **Contratos**: search, creation with installments and first due date, editing of number, debtor, document and holder, cancellation and history.
- **Usuários**: search, role and status editing, password reset.
- **Auditoria**: paginated trail, filtered by action and entity.

## Structure

```text
src/app/
  core/
    constants/     API base, Portuguese labels
    models/        types mirroring the API responses
    http/          error message from Problem Details
    services/      authentication, session, contracts, agreements, administration, theme
    interceptors/  expired session (401) goes back to login
    guards/        authenticated, administrator, guest
    datetime/      pt-BR dates
    i18n/          paginator labels
    validation/    strong password
  features/
    home/ auth/
    dashboard/     contract list, debt, calculation memory, negotiation,
                   agreement, history, boleto viewer
    admin/         contracts, users, audit, dialogs
  shared/          layout, navigation bar, footer, dialog
src/tests/         unit and integration tests
```

## Decisions

- **No token in the browser.** The session lives in an `HttpOnly` cookie; the portal keeps only name and role to build the interface. If the cookie expires, the first 401 response clears that state and leads to login.
- **Same origin.** Calls use the relative `/api` path. In development, `proxy.conf.json` forwards to the local API; in production, nginx does.
- **Amounts come from the server.** The portal computes neither debt nor installments: it shows what the API returns.
- **Errors.** Displayed messages come from the response `detail` field or the first validation error.
- **PDF.** The boleto is downloaded as a blob and shown in an `iframe`.

## Run

```bash
cd frontend
npm ci
npm start      # http://localhost:4200
```

The API must be at `http://localhost:5283`.

## Test

```bash
npm test -- --watch=false --browsers=ChromeHeadless
```

Tests cover the error message, the session interceptor, the authentication service, the guards, login and the dashboard flow (debt → simulation → formalization).

## Container

The `Dockerfile` installs dependencies with `npm ci`, builds the production bundle and serves it with nginx. `nginx-frontend.conf` sets the fallback to `index.html`, the `/api` forwarding and the security headers, including the content policy.

> Angular 22 requires Node.js 22.22 or later; the project is on Angular 21, compatible with Node.js 22.
