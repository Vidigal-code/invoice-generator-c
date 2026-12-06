# Deployment and configuration

## Docker Compose

```bash
cp .env.example .env      # fill in the passwords
docker compose up -d --build
```

| Service | Image | Host port |
|---------|-------|-----------|
| `sqlserver` | SQL Server 2022 | — (internal network only) |
| `api` | .NET 10 (unprivileged user) | `API_PORT` (5283) |
| `frontend` | nginx + Angular | `FRONTEND_PORT` (8081) |

The API waits for the database to be healthy, applies migrations, creates the initial administrator and, when enabled, the demonstration contracts.

## `.env` variables

| Variable | Required | Description |
|----------|----------|-------------|
| `DB_PASSWORD` | yes | Password of the SQL Server `sa` user |
| `ADMIN_USERNAME` | yes | Initial administrator username |
| `ADMIN_EMAIL` | yes | Initial administrator e-mail |
| `ADMIN_PASSWORD` | yes | Initial administrator password (strong password) |
| `SEED_DEMO_DATA` | no | `true` creates demonstration contracts (default) |
| `API_PORT` | no | API port on the host |
| `FRONTEND_PORT` | no | Portal port on the host |

The `.env` file is not versioned.

## API configuration

Any `appsettings.json` key can be overridden by an environment variable, using `__` as separator.

| Key | Description |
|-----|-------------|
| `ConnectionStrings__Default` | SQL Server connection |
| `Database__ApplyMigrationsOnStartup` | Applies migrations at startup |
| `Database__SeedDemoData` | Creates demonstration contracts |
| `Seed__Admin__Username` / `Email` / `Password` | Initial administrator (created only when missing) |
| `Session__IdleTimeoutMinutes` | Inactivity before the session expires |
| `Session__DataProtectionKeysPath` | Folder of the keys protecting the cookie; use a volume |
| `RateLimiting__PermitLimit` / `AuthPermitLimit` / `WindowSeconds` | Rate limits |
| `BusinessClock__TimeZoneId` | Time zone used for due dates |
| `Wallets__Standard__*` | Wallet rules and beneficiary data |

## Production

- Publish the portal behind HTTPS. The API honours proxy headers (`ASPNETCORE_FORWARDEDHEADERS_ENABLED=true`) and marks the cookie as secure when the request arrives over HTTPS.
- Use a dedicated database user, with permission only on the application database, instead of `sa`.
- Keep `Session__DataProtectionKeysPath` on a persistent volume; without it, restarting the API ends every session.
- Set `SEED_DEMO_DATA=false`.
- Replace the beneficiary data in `Wallets__Standard__Billet__*` with the real one.
- With several instances, prefer applying migrations in the pipeline instead of at startup.

## Migrations

```bash
cd backend
dotnet tool restore
dotnet ef migrations add <Name> --project src/InvoiceGenerator.Api --output-dir Infrastructure/Persistence/Migrations
```

## Documentation

The documentation site is published to GitHub Pages by `.github/workflows/gitpagedocs-pages.yml` on every push to `main`.
