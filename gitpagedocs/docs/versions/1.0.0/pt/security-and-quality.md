# Segurança e qualidade

## Autenticação e sessão

- Senhas armazenadas com o *hasher* do ASP.NET Core Identity (PBKDF2 com sal).
- Senha forte obrigatória: 8 a 128 caracteres, com maiúscula, minúscula, número e caractere especial.
- Sessão em cookie `HttpOnly` e `SameSite=Strict`, com expiração deslizante por inatividade (120 minutos por padrão). O JavaScript da página não tem acesso a nenhum token.
- A cada requisição a API confirma que o usuário continua ativo e com o mesmo perfil; desativar um usuário encerra a sessão na hora.
- Login com credenciais erradas responde sempre a mesma mensagem.

## Autorização

- Toda rota exige sessão por padrão; as exceções são declaradas uma a uma.
- Perfis: `User` (devedor) e `Admin`.
- O devedor só alcança contratos, acordos e boletos dos quais é titular. Para os demais a resposta é 404, sem revelar que o recurso existe.

## Proteções

| Proteção | Implementação |
|----------|---------------|
| Limite de requisições | 300 por minuto por cliente; 10 por minuto nas rotas de login e cadastro |
| Tamanho do corpo | 1 MB |
| Cabeçalhos | `X-Content-Type-Options`, `X-Frame-Options`, `Referrer-Policy` e política de conteúdo |
| Validação de entrada | Anotações nos modelos; campos obrigatórios ausentes são recusados |
| Injeção de SQL | Consultas sempre parametrizadas pelo EF Core |
| Segredos | Somente em variáveis de ambiente; nada versionado |
| Erros | *Problem Details* sem pilha nem detalhes internos |

## Auditoria

Registros gravados na mesma transação da operação, com usuário, ação, entidade, detalhes, IP e instante:

`LoginSucceeded`, `LoginFailed`, `UserRegistered`, `UserUpdated`, `PasswordReset`, `ContractCreated`, `ContractUpdated`, `ContractCancelled`, `AgreementFormalized`.

A trilha é consultada em `/api/admin/audit-logs` e, por contrato, em `/api/contracts/{id}/history`.

## Observabilidade

- Logs estruturados; em produção, JSON no console para coleta pelo orquestrador.
- `traceId` em toda resposta de erro, para localizar a requisição nos logs.
- `GET /health` com verificação do banco.

## Testes

```bash
cd backend
dotnet test
```

| Conjunto | O que cobre |
|----------|-------------|
| Domínio | Cálculo de dívida, plano de acordo, divisão de valores, CPF/CNPJ, código de barras, linha digitável, ITF‑25 |
| Integração | Login e sessão, contratos, dívida, simulação, formalização, conflitos, controle de acesso, PDF, administração |

Os testes de integração sobem a aplicação real com `WebApplicationFactory`, banco SQLite em memória e relógio fixo.

Frontend:

```bash
cd frontend
npm test -- --watch=false --browsers=ChromeHeadless
```

## Análise estática

- O backend compila com `TreatWarningsAsErrors` e o conjunto recomendado de analisadores .NET.
- SonarQube, backend e frontend: *quality gate* aprovado, sem *bugs*, vulnerabilidades ou *code smells* abertos. Cobertura de 93% no backend.

Para repetir a análise em uma instância local:

```bash
dotnet tool install --global dotnet-sonarscanner
cd backend
dotnet sonarscanner begin -k:invoice-generator-backend -d:sonar.host.url=<url> -d:sonar.token=<token> \
  -d:sonar.cs.vscoveragexml.reportsPaths=TestResults/coverage.xml -d:sonar.exclusions="**/Migrations/**"
dotnet build --no-incremental
dotnet test --no-build --coverage --coverage-output-format xml --coverage-output coverage.xml
dotnet sonarscanner end -d:sonar.token=<token>
```
