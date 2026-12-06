# Security and quality

## Authentication and session

- Passwords stored with the ASP.NET Core Identity hasher (salted PBKDF2).
- Strong password required: 8 to 128 characters, with upper case, lower case, digit and special character.
- Session in an `HttpOnly`, `SameSite=Strict` cookie with sliding expiration on inactivity (120 minutes by default). Page JavaScript has no access to any token.
- On every request the API confirms the user is still active and has the same role; deactivating a user ends the session immediately.
- Login with wrong credentials always answers the same message.

## Authorization

- Every route requires a session by default; exceptions are declared one by one.
- Roles: `User` (debtor) and `Admin`.
- A debtor only reaches contracts, agreements and boletos they hold. For the others the response is 404, without revealing that the resource exists.

## Protections

| Protection | Implementation |
|------------|----------------|
| Rate limiting | 300 per minute per client; 10 per minute on login and registration routes |
| Body size | 1 MB |
| Headers | `X-Content-Type-Options`, `X-Frame-Options`, `Referrer-Policy` and content policy |
| Input validation | Annotations on the models; missing required fields are refused |
| SQL injection | Queries always parameterized by EF Core |
| Secrets | Environment variables only; nothing versioned |
| Errors | *Problem Details* with no stack trace or internal details |

## Audit

Records written in the same transaction as the operation, with user, action, entity, details, IP and instant:

`LoginSucceeded`, `LoginFailed`, `UserRegistered`, `UserUpdated`, `PasswordReset`, `ContractCreated`, `ContractUpdated`, `ContractCancelled`, `AgreementFormalized`.

The trail is read at `/api/admin/audit-logs` and, per contract, at `/api/contracts/{id}/history`.

## Observability

- Structured logs; in production, JSON on the console for collection by the orchestrator.
- `traceId` in every error response, to find the request in the logs.
- `GET /health` checking the database.

## Tests

```bash
cd backend
dotnet test
```

| Suite | What it covers |
|-------|----------------|
| Domain | Debt calculation, agreement plan, amount splitting, CPF/CNPJ, barcode, digitable line, ITF‑25 |
| Integration | Login and session, contracts, debt, simulation, formalization, conflicts, access control, PDF, administration |

Integration tests start the real application with `WebApplicationFactory`, an in-memory SQLite database and a fixed clock.

Frontend:

```bash
cd frontend
npm test -- --watch=false --browsers=ChromeHeadless
```

## Static analysis

- The backend builds with `TreatWarningsAsErrors` and the recommended .NET analyzer set.
- SonarQube, backend and frontend: quality gate passed, no open bugs, vulnerabilities or code smells. 93% coverage on the backend.

To repeat the analysis on a local instance:

```bash
dotnet tool install --global dotnet-sonarscanner
cd backend
dotnet sonarscanner begin -k:invoice-generator-backend -d:sonar.host.url=<url> -d:sonar.token=<token> \
  -d:sonar.cs.vscoveragexml.reportsPaths=TestResults/coverage.xml -d:sonar.exclusions="**/Migrations/**"
dotnet build --no-incremental
dotnet test --no-build --coverage --coverage-output-format xml --coverage-output coverage.xml
dotnet sonarscanner end -d:sonar.token=<token>
```
