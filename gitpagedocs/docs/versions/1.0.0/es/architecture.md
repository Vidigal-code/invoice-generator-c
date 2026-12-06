# Arquitectura

## Visión general

```text
Navegador ──► nginx (frontend Angular) ──/api──► API ASP.NET Core ──► SQL Server
```

Tres contenedores: frontend, API y base de datos. nginx entrega la aplicación Angular y reenvía `/api` a la API, de modo que todo queda en el mismo origen.

## Backend

Un proyecto de API (`backend/src/InvoiceGenerator.Api`) y uno de pruebas (`backend/tests/InvoiceGenerator.Api.Tests`), en .NET 10.

| Carpeta | Contenido | Depende de |
|---------|-----------|------------|
| `Domain` | Entidades, reglas de la cartera, cálculo de la deuda, plan del acuerdo, boleto FEBRABAN | nada |
| `Application` | Casos de uso (servicios), modelos de entrada y salida, auditoría | `Domain`, `DbContext` |
| `Infrastructure` | EF Core (mapeos, migraciones, carga inicial), PDF, reloj | `Domain` |
| `Api` | Controllers, autenticación, manejo de errores, encabezados de seguridad | `Application` |

### Módulos de dominio

| Módulo | Entrada | Salida |
|--------|---------|--------|
| `DebtCalculator` | cuotas, reglas, fecha de referencia | deuda con memoria de cálculo |
| `AgreementPlanner` | deuda, reglas, cuotas, primer vencimiento | plan del acuerdo o violación de regla |
| `FebrabanBoleto` | emisor, nuestro número, vencimiento, valor | código de barras y línea digitable |
| `InterleavedTwoOfFive` | dígitos | anchos de las barras |

Son funciones puras: sin base de datos, sin HTTP, sin reloj. La fecha siempre es un parámetro.

### Decisiones

- **Sin capa de repositorio.** Los servicios usan el `DbContext` de EF Core, que ya es unidad de trabajo y repositorio. Las pruebas de integración corren sobre una base de datos real en memoria, por lo que no hace falta sustituirlo.
- **Una escritura por caso de uso.** Cada operación llama a `SaveChanges` una vez; acuerdo, cuotas, boletos y auditoría se guardan juntos o no se guardan.
- **Concurrencia por la base de datos.** Un índice único filtrado garantiza un acuerdo activo por contrato. La violación se devuelve como conflicto (409).
- **Reglas en configuración.** El catálogo de carteras se carga y valida al iniciar.
- **Valores calculados en el servidor.** El cliente envía solo condiciones; nunca se aceptan valores de la solicitud.
- **Boleto derivado.** El código de barras y el PDF se producen a partir del boleto guardado, sin almacenar archivos.
- **Reloj de negocio.** Las fechas de vencimiento usan `DateOnly` en la zona horaria configurada; los instantes se guardan en UTC.

## Modelo de datos

```text
User 1───* Contract 1───* Installment
              │
              └──* Agreement 1───* AgreementItem   (memoria de cálculo)
                       │
                       └──* Billet

AuditLog (independiente; referencia entidad y usuario por identificador)
```

| Tabla | Finalidad |
|-------|-----------|
| `Users` | Acceso al portal; perfil `User` o `Admin`. |
| `Contracts` | Contrato del deudor en la cartera; puede tener un usuario titular. |
| `Installments` | Cuotas del contrato: abiertas, pagadas o renegociadas. |
| `Agreements` | Acuerdo, con totales, porcentajes y versión de las reglas aplicadas. |
| `AgreementItems` | Fotografía del cálculo de cada cuota original. |
| `Billets` | Boleto de cada cuota del acuerdo; el identificador es el nuestro número. |
| `AuditLogs` | Quién hizo qué, cuándo y desde dónde. |

Los valores monetarios usan `decimal(18,2)`; las situaciones se guardan como texto.

## Frontend

Aplicación Angular con componentes *standalone*. Vea la página *Frontend*.

## Tecnologías

| Capa | Tecnología |
|------|------------|
| API | ASP.NET Core (.NET 10), EF Core, QuestPDF, OpenAPI |
| Base de datos | SQL Server 2022 |
| Frontend | Angular, Angular Material, nginx |
| Pruebas | xUnit v3, `WebApplicationFactory`, SQLite en memoria; Karma/Jasmine |
| Calidad | Analizadores .NET con advertencias como error, SonarQube |
| Ejecución | Docker Compose |
