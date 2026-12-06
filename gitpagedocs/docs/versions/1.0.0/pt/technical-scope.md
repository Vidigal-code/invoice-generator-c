# Escopo técnico — Carteira de cobrança

Documento de escopo para um time de **7 desenvolvedores full stack** responsável pelos canais digitais da empresa de cobrança. Ele traduz o escopo de negócio em decisões técnicas, fatias de entrega e critérios de aceite.

## 1. Problema

A carteira de cobrança precisa entrar nos canais digitais. Hoje não há, para essa carteira, uma forma de o devedor (ou o operador) consultar a dívida atualizada, negociar um acordo e obter o boleto. Sem isso, a negociação depende de atendimento manual, sem rastreabilidade do valor cobrado.

## 2. Solução

Um portal web e uma API que cobrem o fluxo completo:

1. **Calcular a dívida** a partir das parcelas em aberto do contrato, aplicando as regras da carteira.
2. **Gerar o acordo**: simular condições (parcelas, valores, vencimentos), validar pelas regras da carteira e registrar o acordo vinculado ao contrato e ao cliente.
3. **Emitir boletos** em PDF, um por parcela do acordo, no padrão FEBRABAN.

A importação de contratos e parcelas está **fora do escopo**: os dados já existem no banco. Para demonstração, a aplicação cria contratos fictícios.

## 3. Histórias de usuário

| # | Como | Quero | Para |
|---|------|-------|------|
| 1 | devedor | ver meus contratos da carteira | saber o que posso negociar |
| 2 | devedor | ver a dívida atualizada, parcela a parcela | entender de onde vem cada valor |
| 3 | devedor | simular parcelamentos e datas | escolher a condição que cabe no meu orçamento |
| 4 | devedor | formalizar o acordo simulado | encerrar a pendência |
| 5 | devedor | baixar o boleto em PDF e copiar a linha digitável | pagar no meu banco |
| 6 | devedor | consultar meus acordos e boletos depois | pagar as próximas parcelas |
| 7 | administrador | cadastrar e ajustar contratos e definir o titular | dar acesso ao devedor correto |
| 8 | administrador | consultar a trilha de auditoria | saber quem fez o quê e quando |
| 9 | administrador | gerenciar usuários e perfis | controlar o acesso |
| 10 | área de negócio | alterar multa, juros, descontos e limites sem nova versão | reagir a mudanças da carteira |

## 4. Requisitos funcionais

### 4.1 Cálculo da dívida

- Considera somente parcelas com situação **em aberto**.
- Fórmula por parcela (detalhada em *Regras de negócio*): multa fixa + juros simples pro rata por dia de atraso.
- Devolve a **memória de cálculo**: por parcela, principal, dias em atraso, multa, juros e total; e a versão das regras usada.
- Os totais são sempre a soma das parcelas arredondadas — o que o usuário vê é o que é cobrado.

### 4.2 Geração de acordo

- Condições: quantidade de parcelas e vencimento da primeira; as demais vencem mensalmente.
- Validações da carteira: limite de parcelas, parcela mínima, janela para o primeiro vencimento, contrato apto e sem acordo ativo.
- Desconto sobre encargos por faixa de parcelamento.
- A simulação não grava nada. A formalização **recalcula tudo no servidor**; o cliente nunca envia valores, apenas o total que viu, para detectar simulação desatualizada.
- O acordo guarda uma fotografia do cálculo (itens por parcela original, percentuais, versão das regras).

### 4.3 Emissão de boletos

- Um boleto por parcela do acordo, com código de barras de 44 posições, linha digitável de 47 e código ITF‑25.
- PDF com recibo do pagador e ficha de compensação, refletindo beneficiário, pagador, contrato, acordo, parcela, vencimento e valor.
- O PDF é gerado sob demanda a partir dos dados persistidos, portanto sempre coerente com o acordo.

## 5. Requisitos não funcionais

| Tema | Decisão |
|------|---------|
| Segurança | Sessão em cookie `HttpOnly`/`SameSite=Strict`; autenticação obrigatória por padrão; perfis `User` e `Admin`; devedor só enxerga os próprios contratos (demais respondem 404). |
| Rastreabilidade | Trilha de auditoria gravada na mesma transação da operação; acordo com memória de cálculo imutável. |
| Consistência | Uma transação por caso de uso; índice único impede dois acordos ativos no mesmo contrato, mesmo em requisições simultâneas. |
| Configuração | Regras da carteira, limites e dados do beneficiário em configuração validada na inicialização; segredos apenas em variáveis de ambiente. |
| Erros | Respostas no padrão *Problem Details* (RFC 9457); mensagens de negócio em português; nada de detalhes internos. |
| Desempenho | Listagens paginadas (máximo de 100 itens); consultas de leitura sem rastreamento; limite de requisições por cliente. |
| Observabilidade | Logs estruturados (JSON em produção), `traceId` nas respostas de erro, endpoint `/health` com verificação do banco. |
| Qualidade | Testes de unidade e de integração; análise estática com avisos tratados como erro; SonarQube. |

## 6. Decisões de implementação

- **Backend**: ASP.NET Core em .NET 10 (LTS), um único projeto de API organizado em `Domain`, `Application`, `Infrastructure` e `Api`.
- **Persistência**: SQL Server com EF Core e migrações. O `DbContext` é usado diretamente pelos serviços de aplicação; não há camada de repositório, pois ela só repetiria o que o EF Core já oferece.
- **Domínio puro**: cálculo de dívida, plano de acordo e boleto FEBRABAN são funções sem dependência de banco ou HTTP, testáveis isoladamente.
- **Regras por carteira**: catálogo `Wallets:<carteira>` na configuração. Incluir outra carteira é adicionar uma entrada e um valor no enum.
- **PDF**: QuestPDF, com o código de barras desenhado como SVG.
- **Frontend**: Angular com componentes *standalone*, servido por nginx, que também encaminha `/api` para a API (mesma origem, sem CORS).
- **Infraestrutura**: Docker Compose com SQL Server, API e frontend.

Fila, cache distribuído, armazenamento de objetos e mecanismo de busca **não são necessários** para este escopo e ficaram de fora. Devem ser reavaliados quando houver volume ou requisito que os justifique.

## 7. Decisões de teste

- **Unidade (domínio)**: cálculo de dívida, plano de acordo, divisão de valores, CPF/CNPJ, código de barras e linha digitável — incluindo um boleto público de referência e a virada do fator de vencimento em 22/02/2025.
- **Integração (API)**: aplicação real sobre banco em memória e relógio fixo, cobrindo o fluxo completo, validações, conflitos, controle de acesso e a entrega do PDF.
- Os testes verificam comportamento pelas interfaces públicas (HTTP e funções de domínio), não detalhes internos.

## 8. Organização do time (7 pessoas)

Trabalho por **fatias verticais**: cada fatia entrega banco, API, tela e testes de uma capacidade, e é demonstrável ao final.

| Frente | Pessoas | Responsabilidade |
|--------|---------|------------------|
| Liderança técnica | 1 | Arquitetura, revisão de código, contratos de API, apoio às frentes. Também desenvolve. |
| Dívida | 2 | Regras da carteira, cálculo, memória de cálculo, tela de dívida. |
| Acordo | 2 | Simulação, formalização, concorrência, auditoria, telas de negociação e histórico. |
| Boleto e plataforma | 2 | Padrão FEBRABAN, PDF, visualização; autenticação, administração, esteira e ambientes. |

Cerimônias: planejamento semanal, reunião diária de 15 minutos, revisão com a área de negócio ao fim de cada semana. Todo código entra por *pull request* com revisão de outra pessoa.

## 9. Fatias de entrega

| # | Fatia | Bloqueada por | Critério de aceite |
|---|-------|---------------|--------------------|
| 1 | Esqueleto: API, banco, login e esteira | — | Usuário entra no portal; `/health` responde; testes rodam na esteira. |
| 2 | Contratos da carteira com controle de acesso | 1 | Devedor lista só os próprios contratos; administrador vê todos. |
| 3 | Regras da carteira e cálculo da dívida | 2 | Dívida confere com a planilha de casos acordada com o negócio; memória de cálculo visível. |
| 4 | Simulação de acordo | 3 | Limites e descontos da carteira aplicados; violações explicadas ao usuário. |
| 5 | Formalização de acordo | 4 | Acordo vinculado a contrato e cliente; segunda formalização recusada; evento auditado. |
| 6 | Boleto FEBRABAN (código de barras e linha digitável) | — | Vetores de referência conferem dígito a dígito. |
| 7 | Boleto em PDF e visualização | 5, 6 | PDF abre no portal, com dados do acordo e do devedor; linha digitável copiável. |
| 8 | Administração: contratos, usuários e auditoria | 2 | Administrador cadastra contrato, define titular e consulta a trilha. |
| 9 | Endurecimento: limites de requisição, cabeçalhos, logs, SonarQube | 1 | *Quality gate* aprovado; sem vulnerabilidades abertas. |
| 10 | Homologação e implantação | 7, 8, 9 | Roteiro de homologação aprovado pelo negócio; implantação reproduzível. |

As fatias 6, 8 e 9 correm em paralelo às demais.

## 10. Cronograma estimado

Estimativa para o time de 7, em três semanas:

| Semana | Entregas |
|--------|----------|
| 1 | Fatias 1, 2, 3 e 6 |
| 2 | Fatias 4, 5, 7 e 8 |
| 3 | Fatias 9 e 10, correções da homologação |

A estimativa assume regras de carteira já definidas pelo negócio e dados de contratos disponíveis.

## 11. Fora do escopo

- Importação de contratos e parcelas.
- Registro do boleto no banco e arquivos de remessa/retorno (CNAB).
- Baixa de pagamento e conciliação.
- Pix, cartão e outras formas de pagamento.
- Notificações por e‑mail, SMS ou WhatsApp.
- Outras carteiras (a estrutura já permite incluí‑las).

## 12. Riscos e pontos de atenção

| Risco | Mitigação |
|-------|-----------|
| Regras da carteira mudarem durante o projeto | Regras em configuração, com versão registrada em cada acordo. |
| Divergência de centavos entre telas e boletos | Arredondamento por parcela e diferença concentrada na primeira; testes cobrindo os casos. |
| Dois acordos para o mesmo contrato | Índice único no banco, além da validação de aplicação. |
| Boleto fora do padrão | Vetores de referência nos testes; homologação com o banco antes de registrar boletos reais. |
| Dados fictícios do beneficiário | Banco `999`, agência e conta são de demonstração e devem ser trocados na configuração antes do uso real. |

## 13. Definição de pronto

- Critérios de aceite da fatia atendidos e demonstrados.
- Testes de unidade e de integração passando na esteira.
- Compilação sem avisos; *quality gate* do SonarQube aprovado.
- Sem segredos no código; configuração documentada.
- Documentação atualizada em português, inglês e espanhol.
