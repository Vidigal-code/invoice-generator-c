# Invoice Generator — Carteira de cobrança

🇧🇷 Português · [🇺🇸 English](README.en.md)

Portal de negociação de dívidas da carteira de cobrança: calcula a dívida a partir das parcelas em aberto, gera o acordo e emite os boletos em PDF.

## O desafio e onde cada item está

| Entregável | Onde |
|------------|------|
| **Escopo técnico** para o time de 7 desenvolvedores | [Escopo técnico](gitpagedocs/docs/versions/1.0.0/pt/technical-scope.md) |
| **Solução em C#** | [`backend/`](backend/README.md) |
| Carteira de cobrança implementada | Regras em `Wallets:Standard` ([regras de negócio](gitpagedocs/docs/versions/1.0.0/pt/business-rules.md)) |
| Cálculo de dívida com base nas parcelas em aberto | `Domain/Debt/DebtCalculator.cs` · `GET /api/contracts/{id}/debt` |
| Módulo de geração de acordos | `Domain/Agreements/AgreementPlanner.cs` · `POST /api/agreements` |
| Boletos em PDF vinculados aos acordos | `Domain/Billets` · `Infrastructure/Pdf` · `GET /api/billets/{id}/pdf` |
| Front para visualização | [`frontend/`](frontend/README.md) |

A importação de contratos e parcelas não faz parte do escopo; a aplicação cria contratos de demonstração.

## Como executar

Pré-requisito: Docker.

```bash
cp .env.example .env        # defina DB_PASSWORD e ADMIN_PASSWORD
docker compose up -d --build
```

| Endereço | O quê |
|----------|-------|
| http://localhost:8081 | Portal |
| http://localhost:5283/health | Saúde da API |

Entre com o usuário e a senha definidos em `ADMIN_USERNAME` e `ADMIN_PASSWORD`. As senhas precisam ter 8 ou mais caracteres, com maiúscula, minúscula, número e caractere especial.

### Roteiro de demonstração

1. Na tela **Carteira de cobrança**, escolha um contrato `CT-2026-…` e clique em **Calcular dívida**: aparecem os totais e a memória de cálculo por parcela.
2. Escolha a quantidade de parcelas e o primeiro vencimento e clique em **Simular**.
3. Clique em **Formalizar acordo**: o acordo é registrado e os boletos são criados.
4. Clique em **Ver boleto** para abrir o PDF ou copie a linha digitável.
5. Em **Histórico de acordos**, reabra o acordo; em **Administração**, veja contratos, usuários e a trilha de auditoria.

## Regras da carteira

| Regra | Valor |
|-------|-------|
| Multa | 2% do principal da parcela vencida |
| Juros | 1% ao mês, simples, pro rata por dia |
| Desconto sobre encargos | à vista 50% · até 6 parcelas 20% · até 12 parcelas 0% |
| Parcelas do acordo | até 12, mínimo de R$ 50,00 cada |
| Primeiro vencimento | em até 10 dias |

Tudo é configurável, sem alterar código. Detalhes em [regras de negócio](gitpagedocs/docs/versions/1.0.0/pt/business-rules.md).

## Estrutura

```text
backend/     API ASP.NET Core (.NET 10), EF Core, SQL Server, testes
frontend/    Portal Angular servido por nginx
gitpagedocs/ Documentação (português e inglês)
```

## Desenvolvimento

Backend (.NET 10 SDK e um SQL Server acessível):

```bash
cd backend
dotnet user-secrets --project src/InvoiceGenerator.Api set "ConnectionStrings:Default" "<conexão>"
dotnet user-secrets --project src/InvoiceGenerator.Api set "Seed:Admin:Username" "admin"
dotnet user-secrets --project src/InvoiceGenerator.Api set "Seed:Admin:Email" "admin@example.com"
dotnet user-secrets --project src/InvoiceGenerator.Api set "Seed:Admin:Password" "<senha forte>"
dotnet run --project src/InvoiceGenerator.Api     # http://localhost:5283 · /swagger
dotnet test
```

Frontend (Node.js 22):

```bash
cd frontend
npm ci
npm start      # http://localhost:4200, com /api encaminhado para a API local
npm test
```

## Qualidade

- Backend: 92 testes (unidade e integração), compilação sem avisos.
- Frontend: 28 testes (serviços, interceptador, guardas e fluxo do painel).
- SonarQube (backend e frontend): *quality gate* aprovado, nenhum *bug*, vulnerabilidade ou *code smell* aberto; 93% de cobertura no backend.

## Documentação

| Página | Conteúdo |
|--------|----------|
| [Escopo técnico](gitpagedocs/docs/versions/1.0.0/pt/technical-scope.md) | Problema, requisitos, decisões, time, fatias e cronograma |
| [Regras de negócio](gitpagedocs/docs/versions/1.0.0/pt/business-rules.md) | Fórmula da dívida, acordo e boleto |
| [Arquitetura](gitpagedocs/docs/versions/1.0.0/pt/architecture.md) | Estrutura, decisões e modelo de dados |
| [Referência da API](gitpagedocs/docs/versions/1.0.0/pt/api-reference.md) | Rotas, exemplos e erros |
| [Frontend](gitpagedocs/docs/versions/1.0.0/pt/frontend.md) | Telas e estrutura do portal |
| [Segurança e qualidade](gitpagedocs/docs/versions/1.0.0/pt/security-and-quality.md) | Sessão, autorização, auditoria e testes |
| [Implantação](gitpagedocs/docs/versions/1.0.0/pt/deployment.md) | Docker Compose, variáveis e produção |

Site: https://vidigal-code.github.io/invoice-generator-c/

## Observações

- Os dados do beneficiário do boleto (banco `999`) são fictícios. O boleto segue o leiaute FEBRABAN, mas não é registrado em banco.
- O PDF é gerado com QuestPDF sob a licença Community; verifique os termos antes de uso comercial.
