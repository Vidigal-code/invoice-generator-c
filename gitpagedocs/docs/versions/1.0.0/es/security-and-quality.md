# Seguridad y calidad

## Autenticación y sesión

- Contraseñas almacenadas con el *hasher* de ASP.NET Core Identity (PBKDF2 con sal).
- Contraseña fuerte obligatoria: 8 a 128 caracteres, con mayúscula, minúscula, número y carácter especial.
- Sesión en cookie `HttpOnly` y `SameSite=Strict`, con expiración deslizante por inactividad (120 minutos por defecto). El JavaScript de la página no tiene acceso a ningún token.
- En cada solicitud la API confirma que el usuario sigue activo y con el mismo perfil; desactivar un usuario cierra la sesión de inmediato.
- El login con credenciales incorrectas responde siempre el mismo mensaje.

## Autorización

- Toda ruta exige sesión por defecto; las excepciones se declaran una a una.
- Perfiles: `User` (deudor) y `Admin`.
- El deudor solo alcanza los contratos, acuerdos y boletos de los que es titular. Para los demás la respuesta es 404, sin revelar que el recurso existe.

## Protecciones

| Protección | Implementación |
|------------|----------------|
| Límite de solicitudes | 300 por minuto por cliente; 10 por minuto en las rutas de login y registro |
| Tamaño del cuerpo | 1 MB |
| Encabezados | `X-Content-Type-Options`, `X-Frame-Options`, `Referrer-Policy` y política de contenido |
| Validación de entrada | Anotaciones en los modelos; los campos obligatorios ausentes se rechazan |
| Inyección de SQL | Consultas siempre parametrizadas por EF Core |
| Secretos | Solo en variables de entorno; nada versionado |
| Errores | *Problem Details* sin traza de pila ni detalles internos |

## Auditoría

Registros guardados en la misma transacción de la operación, con usuario, acción, entidad, detalles, IP e instante:

`LoginSucceeded`, `LoginFailed`, `UserRegistered`, `UserUpdated`, `PasswordReset`, `ContractCreated`, `ContractUpdated`, `ContractCancelled`, `AgreementFormalized`.

El registro se consulta en `/api/admin/audit-logs` y, por contrato, en `/api/contracts/{id}/history`.

## Observabilidad

- Logs estructurados; en producción, JSON en la consola para que el orquestador los recolecte.
- `traceId` en toda respuesta de error, para ubicar la solicitud en los logs.
- `GET /health` con verificación de la base de datos.

## Pruebas

```bash
cd backend
dotnet test
```

| Conjunto | Qué cubre |
|----------|-----------|
| Dominio | Cálculo de la deuda, plan del acuerdo, división de valores, CPF/CNPJ, código de barras, línea digitable, ITF‑25 |
| Integración | Login y sesión, contratos, deuda, simulación, formalización, conflictos, control de acceso, PDF, administración |

Las pruebas de integración levantan la aplicación real con `WebApplicationFactory`, base de datos SQLite en memoria y reloj fijo.

Frontend:

```bash
cd frontend
npm test -- --watch=false --browsers=ChromeHeadless
```

## Análisis estático

- El backend compila con `TreatWarningsAsErrors` y el conjunto recomendado de analizadores .NET.
- SonarQube, backend y frontend: *quality gate* aprobado, sin *bugs*, vulnerabilidades ni *code smells* abiertos. Cobertura del 93% en el backend.

Para repetir el análisis en una instancia local:

```bash
dotnet tool install --global dotnet-sonarscanner
cd backend
dotnet sonarscanner begin -k:invoice-generator-backend -d:sonar.host.url=<url> -d:sonar.token=<token> \
  -d:sonar.cs.vscoveragexml.reportsPaths=TestResults/coverage.xml -d:sonar.exclusions="**/Migrations/**"
dotnet build --no-incremental
dotnet test --no-build --coverage --coverage-output-format xml --coverage-output coverage.xml
dotnet sonarscanner end -d:sonar.token=<token>
```
