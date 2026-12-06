# Arquitetura

## Visão geral

```text
Navegador ──► nginx (frontend Angular) ──/api──► API ASP.NET Core ──► SQL Server
```

Três contêineres: frontend, API e banco. O nginx entrega a aplicação Angular e encaminha `/api` para a API, de modo que tudo fica na mesma origem.

## Backend

Um projeto de API (`backend/src/InvoiceGenerator.Api`) e um de testes (`backend/tests/InvoiceGenerator.Api.Tests`), em .NET 10.

| Pasta | Conteúdo | Depende de |
|-------|----------|------------|
| `Domain` | Entidades, regras da carteira, cálculo de dívida, plano de acordo, boleto FEBRABAN | nada |
| `Application` | Casos de uso (serviços), modelos de entrada e saída, auditoria | `Domain`, `DbContext` |
| `Infrastructure` | EF Core (mapeamentos, migrações, carga inicial), PDF, relógio | `Domain` |
| `Api` | Controllers, autenticação, tratamento de erros, cabeçalhos de segurança | `Application` |

### Módulos de domínio

| Módulo | Entrada | Saída |
|--------|---------|-------|
| `DebtCalculator` | parcelas, regras, data de referência | dívida com memória de cálculo |
| `AgreementPlanner` | dívida, regras, parcelas, primeiro vencimento | plano do acordo ou violação de regra |
| `FebrabanBoleto` | emissor, nosso número, vencimento, valor | código de barras e linha digitável |
| `InterleavedTwoOfFive` | dígitos | larguras das barras |

São funções puras: sem banco, sem HTTP, sem relógio. A data é sempre um parâmetro.

### Decisões

- **Sem camada de repositório.** Os serviços usam o `DbContext` do EF Core, que já é unidade de trabalho e repositório. Os testes de integração rodam sobre um banco real em memória, então não há necessidade de substituí‑lo.
- **Uma gravação por caso de uso.** Cada operação chama `SaveChanges` uma vez; acordo, parcelas, boletos e auditoria são gravados juntos ou não são gravados.
- **Concorrência pelo banco.** Um índice único filtrado garante um acordo ativo por contrato. A violação é devolvida como conflito (409).
- **Regras em configuração.** O catálogo de carteiras é carregado e validado na inicialização.
- **Valores calculados no servidor.** O cliente envia apenas condições; valores nunca são aceitos da requisição.
- **Boleto derivado.** Código de barras e PDF são produzidos a partir do boleto gravado, sem armazenar arquivos.
- **Relógio de negócio.** Datas de vencimento usam `DateOnly` no fuso configurado; instantes são gravados em UTC.

## Modelo de dados

```text
User 1───* Contract 1───* Installment
              │
              └──* Agreement 1───* AgreementItem   (memória de cálculo)
                       │
                       └──* Billet

AuditLog (independente; referencia entidade e usuário por identificador)
```

| Tabela | Finalidade |
|--------|------------|
| `Users` | Acesso ao portal; perfil `User` ou `Admin`. |
| `Contracts` | Contrato do devedor na carteira; pode ter um usuário titular. |
| `Installments` | Parcelas do contrato: em aberto, pagas ou renegociadas. |
| `Agreements` | Acordo, com totais, percentuais e versão das regras aplicadas. |
| `AgreementItems` | Fotografia do cálculo de cada parcela original. |
| `Billets` | Boleto de cada parcela do acordo; o identificador é o nosso número. |
| `AuditLogs` | Quem fez o quê, quando e de onde. |

Valores monetários usam `decimal(18,2)`; situações são gravadas como texto.

## Frontend

Aplicação Angular com componentes *standalone*. Veja a página *Frontend*.

## Tecnologias

| Camada | Tecnologia |
|--------|------------|
| API | ASP.NET Core (.NET 10), EF Core, QuestPDF, OpenAPI |
| Banco | SQL Server 2022 |
| Frontend | Angular, Angular Material, nginx |
| Testes | xUnit v3, `WebApplicationFactory`, SQLite em memória; Karma/Jasmine |
| Qualidade | Analisadores .NET com avisos como erro, SonarQube |
| Execução | Docker Compose |
