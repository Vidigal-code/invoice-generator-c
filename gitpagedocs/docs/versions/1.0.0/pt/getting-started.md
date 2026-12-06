# Primeiros passos

O **Invoice Generator** é o portal de negociação da carteira de cobrança. Ele cobre três capacidades:

1. **Cálculo de dívida** a partir das parcelas em aberto do contrato.
2. **Geração de acordo**, com simulação e validação pelas regras da carteira.
3. **Emissão de boletos** em PDF, um por parcela do acordo.

## Executar com Docker

```bash
cp .env.example .env        # defina DB_PASSWORD e ADMIN_PASSWORD
docker compose up -d --build
```

| Endereço | O quê |
|----------|-------|
| http://localhost:8081 | Portal |
| http://localhost:5283/health | Saúde da API |

Entre com `ADMIN_USERNAME` e `ADMIN_PASSWORD`. A aplicação cria quatro contratos de demonstração (`CT-2026-0001` a `CT-2026-0004`) com parcelas vencidas e a vencer.

## Fluxo no portal

1. **Calcular dívida** em um contrato ativo: totais e memória de cálculo por parcela.
2. **Simular** o acordo escolhendo parcelas e primeiro vencimento.
3. **Formalizar acordo**: o contrato passa a negociado e os boletos são criados.
4. **Ver boleto** em PDF ou copiar a linha digitável.

Em **Histórico de acordos** ficam os acordos já formalizados, com a memória de cálculo e os boletos.

## Perfis

| Perfil | Pode |
|--------|------|
| `User` | Ver e negociar os contratos dos quais é titular |
| `Admin` | Ver todos os contratos, cadastrar e cancelar contratos, gerenciar usuários e consultar a auditoria |

Um usuário cadastrado pelo portal começa sem contratos; o administrador define o titular de cada contrato.

## Próximas páginas

- **Escopo técnico**: o documento de escopo para o time.
- **Regras de negócio**: fórmulas e validações.
- **Arquitetura** e **Referência da API**: como a solução foi construída.
- **Implantação e configuração**: variáveis e cuidados de produção.
