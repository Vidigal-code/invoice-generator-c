# Frontend

Portal em Angular 21 com componentes *standalone* e Angular Material. Em produção é servido por nginx, que também encaminha `/api` para a API.

## Telas

| Rota | Acesso | Conteúdo |
|------|--------|----------|
| `/` | público | Apresentação do portal |
| `/login`, `/register` | visitante | Entrada e cadastro |
| `/dashboard` | autenticado | Fluxo da carteira: contratos, dívida, negociação, acordo e boletos |
| `/admin` | `Admin` | Contratos, usuários e auditoria |

### Painel da carteira

1. **Contratos**: número, carteira, devedor e situação; contratos ativos têm a ação **Calcular dívida**.
2. **Dívida atualizada**: principal, multa, juros e total; regras aplicadas (data de referência, percentuais, versão); memória de cálculo por parcela.
3. **Negociação**: quantidade de parcelas, com o desconto da faixa, e primeiro vencimento limitado à janela da carteira. **Simular** mostra desconto, total e cronograma.
4. **Formalizar acordo**: envia as condições e o total simulado. A resposta mostra o acordo com seus boletos.
5. **Boletos**: linha digitável com botão de cópia e **Ver boleto**, que abre o PDF na página, com opções de baixar e abrir em nova aba.
6. **Histórico de acordos**: reabre qualquer acordo com a memória de cálculo e os boletos.

### Administração

- **Contratos**: busca, cadastro com parcelas e primeiro vencimento, edição de número, devedor, documento e titular, cancelamento e histórico.
- **Usuários**: busca, edição de perfil e situação, redefinição de senha.
- **Auditoria**: trilha paginada, com filtro por ação e entidade.

## Estrutura

```text
src/app/
  core/
    constants/     base da API, rótulos em português
    models/        tipos que espelham as respostas da API
    http/          mensagem de erro a partir de Problem Details
    services/      autenticação, sessão, contratos, acordos, administração, tema
    interceptors/  sessão expirada (401) volta para o login
    guards/        autenticado, administrador, visitante
    datetime/      datas em pt-BR
    i18n/          textos do paginador
    validation/    senha forte
  features/
    home/ auth/
    dashboard/     lista de contratos, dívida, memória de cálculo, negociação,
                   acordo, histórico, visualizador de boleto
    admin/         contratos, usuários, auditoria, diálogos
  shared/          layout, barra de navegação, rodapé, diálogo
src/tests/         testes de unidade e de integração
```

## Decisões

- **Sem token no navegador.** A sessão fica em cookie `HttpOnly`; o portal guarda apenas nome e perfil para montar a interface. Se o cookie expirar, a primeira resposta 401 limpa esse estado e leva ao login.
- **Mesma origem.** As chamadas usam o caminho relativo `/api`. Em desenvolvimento, `proxy.conf.json` encaminha para a API local; em produção, o nginx.
- **Valores vêm do servidor.** O portal não calcula dívida nem parcelas: exibe o que a API devolve.
- **Erros.** As mensagens exibidas vêm do campo `detail` da resposta ou do primeiro erro de validação.
- **PDF.** O boleto é baixado como *blob* e exibido em um `iframe`.

## Executar

```bash
cd frontend
npm ci
npm start      # http://localhost:4200
```

A API precisa estar em `http://localhost:5283`.

## Testar

```bash
npm test -- --watch=false --browsers=ChromeHeadless
```

Os testes cobrem a mensagem de erro, o interceptador de sessão, o serviço de autenticação, os guardas, o login e o fluxo do painel (dívida → simulação → formalização).

## Contêiner

O `Dockerfile` instala dependências com `npm ci`, gera o pacote de produção e o entrega com nginx. O `nginx-frontend.conf` define o retorno para `index.html`, o encaminhamento de `/api` e os cabeçalhos de segurança, incluindo a política de conteúdo.

> Angular 22 exige Node.js 22.22 ou superior; o projeto está em Angular 21, compatível com Node.js 22.
