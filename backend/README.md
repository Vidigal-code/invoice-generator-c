# Backend

## 🇧🇷 Descrição em Português

<details>
<summary><strong>Ver detalhes</strong></summary>

API ASP.NET Core (.NET 10) da carteira de cobrança.

```text
src/InvoiceGenerator.Api/
  Domain/          entidades e regras puras (dívida, acordo, boleto)
  Application/     casos de uso e modelos de entrada e saída
  Infrastructure/  EF Core, migrações, PDF, relógio
  Api/             controllers, sessão, erros, cabeçalhos
tests/InvoiceGenerator.Api.Tests/
  Domain/          testes de unidade
  Integration/     testes da API sobre SQLite em memória
```

```bash
dotnet run --project src/InvoiceGenerator.Api   # http://localhost:5283 · /swagger em desenvolvimento
dotnet test
```

A conexão com o banco e o administrador inicial vêm de *user secrets* ou variáveis de ambiente (`ConnectionStrings__Default`, `Seed__Admin__*`). Veja o [README principal](../README.md) e a [arquitetura](../gitpagedocs/docs/versions/1.0.0/pt/architecture.md).

</details>

## 🇺🇸 English Description

<details>
<summary><strong>View details</strong></summary>

ASP.NET Core (.NET 10) API for the collection wallet.

```text
src/InvoiceGenerator.Api/
  Domain/          entities and pure rules (debt, agreement, boleto)
  Application/     use cases and input/output models
  Infrastructure/  EF Core, migrations, PDF, clock
  Api/             controllers, session, errors, headers
tests/InvoiceGenerator.Api.Tests/
  Domain/          unit tests
  Integration/     API tests over in-memory SQLite
```

```bash
dotnet run --project src/InvoiceGenerator.Api   # http://localhost:5283 · /swagger in development
dotnet test
```

The database connection and the initial administrator come from user secrets or environment variables (`ConnectionStrings__Default`, `Seed__Admin__*`). See the [main README](../README.md) and the [architecture](../gitpagedocs/docs/versions/1.0.0/en/architecture.md).

</details>
