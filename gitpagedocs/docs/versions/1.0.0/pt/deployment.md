# Implantação e configuração

## Docker Compose

```bash
cp .env.example .env      # preencha as senhas
docker compose up -d --build
```

| Serviço | Imagem | Porta no host |
|---------|--------|---------------|
| `sqlserver` | SQL Server 2022 | — (somente rede interna) |
| `api` | .NET 10 (usuário sem privilégios) | `API_PORT` (5283) |
| `frontend` | nginx + Angular | `FRONTEND_PORT` (8081) |

A API espera o banco ficar saudável, aplica as migrações, cria o administrador inicial e, se habilitado, os contratos de demonstração.

## Variáveis do `.env`

| Variável | Obrigatória | Descrição |
|----------|-------------|-----------|
| `DB_PASSWORD` | sim | Senha do usuário `sa` do SQL Server |
| `ADMIN_USERNAME` | sim | Usuário do administrador inicial |
| `ADMIN_EMAIL` | sim | E‑mail do administrador inicial |
| `ADMIN_PASSWORD` | sim | Senha do administrador inicial (senha forte) |
| `SEED_DEMO_DATA` | não | `true` cria contratos de demonstração (padrão) |
| `API_PORT` | não | Porta da API no host |
| `FRONTEND_PORT` | não | Porta do portal no host |

O arquivo `.env` não é versionado.

## Configuração da API

Qualquer chave do `appsettings.json` pode ser sobrescrita por variável de ambiente, usando `__` como separador.

| Chave | Descrição |
|-------|-----------|
| `ConnectionStrings__Default` | Conexão com o SQL Server |
| `Database__ApplyMigrationsOnStartup` | Aplica migrações ao iniciar |
| `Database__SeedDemoData` | Cria contratos de demonstração |
| `Seed__Admin__Username` / `Email` / `Password` | Administrador inicial (criado só se não existir) |
| `Session__IdleTimeoutMinutes` | Inatividade até expirar a sessão |
| `Session__DataProtectionKeysPath` | Pasta das chaves que protegem o cookie; use um volume |
| `RateLimiting__PermitLimit` / `AuthPermitLimit` / `WindowSeconds` | Limites de requisição |
| `BusinessClock__TimeZoneId` | Fuso usado para vencimentos |
| `Wallets__Standard__*` | Regras da carteira e dados do beneficiário |

## Produção

- Publique o portal atrás de HTTPS. A API reconhece os cabeçalhos do proxy (`ASPNETCORE_FORWARDEDHEADERS_ENABLED=true`) e marca o cookie como seguro quando a requisição chega por HTTPS.
- Use um usuário de banco próprio, com permissão apenas no banco da aplicação, no lugar de `sa`.
- Mantenha `Session__DataProtectionKeysPath` em volume persistente; sem ele, reiniciar a API encerra todas as sessões.
- Defina `SEED_DEMO_DATA=false`.
- Substitua os dados do beneficiário em `Wallets__Standard__Billet__*` pelos reais.
- Em ambientes com várias instâncias, prefira aplicar as migrações na esteira em vez de na inicialização.

## Migrações

```bash
cd backend
dotnet tool restore
dotnet ef migrations add <Nome> --project src/InvoiceGenerator.Api --output-dir Infrastructure/Persistence/Migrations
```

## Documentação

O site de documentação é publicado no GitHub Pages pelo fluxo `.github/workflows/gitpagedocs-pages.yml` a cada envio para `main`.
