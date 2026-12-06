# Despliegue y configuración

## Docker Compose

```bash
cp .env.example .env      # complete las contraseñas
docker compose up -d --build
```

| Servicio | Imagen | Puerto en el host |
|----------|--------|-------------------|
| `sqlserver` | SQL Server 2022 | — (solo red interna) |
| `api` | .NET 10 (usuario sin privilegios) | `API_PORT` (5283) |
| `frontend` | nginx + Angular | `FRONTEND_PORT` (8081) |

La API espera a que la base de datos esté saludable, aplica las migraciones, crea el administrador inicial y, si está habilitado, los contratos de demostración.

## Variables del `.env`

| Variable | Obligatoria | Descripción |
|----------|-------------|-------------|
| `DB_PASSWORD` | sí | Contraseña del usuario `sa` de SQL Server |
| `ADMIN_USERNAME` | sí | Usuario del administrador inicial |
| `ADMIN_EMAIL` | sí | Correo del administrador inicial |
| `ADMIN_PASSWORD` | sí | Contraseña del administrador inicial (contraseña fuerte) |
| `SEED_DEMO_DATA` | no | `true` crea contratos de demostración (por defecto) |
| `API_PORT` | no | Puerto de la API en el host |
| `FRONTEND_PORT` | no | Puerto del portal en el host |

El archivo `.env` no se versiona.

## Configuración de la API

Cualquier clave de `appsettings.json` puede sobrescribirse con una variable de entorno, usando `__` como separador.

| Clave | Descripción |
|-------|-------------|
| `ConnectionStrings__Default` | Conexión con SQL Server |
| `Database__ApplyMigrationsOnStartup` | Aplica las migraciones al iniciar |
| `Database__SeedDemoData` | Crea contratos de demostración |
| `Seed__Admin__Username` / `Email` / `Password` | Administrador inicial (se crea solo si no existe) |
| `Session__IdleTimeoutMinutes` | Inactividad hasta que expira la sesión |
| `Session__DataProtectionKeysPath` | Carpeta de las claves que protegen la cookie; use un volumen |
| `RateLimiting__PermitLimit` / `AuthPermitLimit` / `WindowSeconds` | Límites de solicitudes |
| `BusinessClock__TimeZoneId` | Zona horaria usada para los vencimientos |
| `Wallets__Standard__*` | Reglas de la cartera y datos del beneficiario |

## Producción

- Publique el portal detrás de HTTPS. La API reconoce los encabezados del proxy (`ASPNETCORE_FORWARDEDHEADERS_ENABLED=true`) y marca la cookie como segura cuando la solicitud llega por HTTPS.
- Use un usuario de base de datos propio, con permiso solo sobre la base de la aplicación, en lugar de `sa`.
- Mantenga `Session__DataProtectionKeysPath` en un volumen persistente; sin él, reiniciar la API cierra todas las sesiones.
- Defina `SEED_DEMO_DATA=false`.
- Sustituya los datos del beneficiario en `Wallets__Standard__Billet__*` por los reales.
- En entornos con varias instancias, prefiera aplicar las migraciones en el pipeline en lugar de al iniciar.

## Migraciones

```bash
cd backend
dotnet tool restore
dotnet ef migrations add <Nombre> --project src/InvoiceGenerator.Api --output-dir Infrastructure/Persistence/Migrations
```

## Documentación

El sitio de documentación se publica en GitHub Pages mediante el flujo `.github/workflows/gitpagedocs-pages.yml` en cada envío a `main`.
