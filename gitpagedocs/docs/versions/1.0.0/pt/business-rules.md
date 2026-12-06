# Regras de negócio

Regras da carteira de cobrança aplicadas pela API. Todos os parâmetros ficam em `Wallets:Standard` no `appsettings.json` e podem ser sobrescritos por variáveis de ambiente.

## Parâmetros da carteira

| Parâmetro | Valor padrão | Chave |
|-----------|--------------|-------|
| Versão das regras | `2026.1` | `RulesVersion` |
| Multa por atraso | 2% do principal | `PenaltyPercent` |
| Juros de mora | 1% ao mês, simples, pro rata por dia | `MonthlyInterestPercent` |
| Máximo de parcelas do acordo | 12 | `MaxInstallments` |
| Parcela mínima | R$ 50,00 | `MinInstallmentAmount` |
| Prazo para o primeiro vencimento | até 10 dias | `MaxDaysToFirstDueDate` |
| Desconto sobre encargos | à vista 50%; até 6 parcelas 20%; até 12 parcelas 0% | `DiscountTiers` |

A configuração é validada na inicialização: a aplicação não sobe com regras incoerentes.

## Cálculo da dívida

Entram no cálculo apenas as parcelas **em aberto** do contrato. Para cada uma:

```text
dias em atraso = máximo(0, data de referência − vencimento)
multa          = principal × 2%                    (somente se houver atraso)
juros          = principal × 1% ÷ 30 × dias em atraso
total          = principal + multa + juros
```

- Multa e juros são arredondados para centavos **em cada parcela** (meio centavo arredonda para cima).
- A dívida do contrato é a soma das parcelas já arredondadas.
- A data de referência é o dia corrente no fuso `America/Sao_Paulo`.

### Exemplo

Parcela de R$ 1.000,00 vencida há 30 dias:

| Componente | Conta | Valor |
|------------|-------|-------|
| Principal | — | R$ 1.000,00 |
| Multa | 1.000,00 × 2% | R$ 20,00 |
| Juros | 1.000,00 × 1% ÷ 30 × 30 | R$ 10,00 |
| **Total** | | **R$ 1.030,00** |

### Rastreabilidade

A resposta do cálculo traz, para cada parcela, principal, dias em atraso, multa, juros e total, além da versão e dos percentuais das regras. Ao formalizar um acordo, essa memória é gravada junto com ele e não muda mais, mesmo que as regras mudem.

## Acordo

### Condições

- **Quantidade de parcelas**: de 1 até o máximo da carteira.
- **Vencimento da primeira parcela**: de hoje até hoje + 10 dias. As demais vencem no mesmo dia dos meses seguintes.

### Valores

```text
encargos = multa + juros
desconto = encargos × percentual da faixa
total    = principal + encargos − desconto
```

O total é dividido em parcelas iguais; a diferença de centavos fica na primeira. A soma das parcelas é sempre igual ao total.

### Validações

| Regra | Resposta |
|-------|----------|
| Contrato inexistente ou de outro titular | 404 |
| Contrato não está ativo ou não tem parcelas em aberto | 422 |
| Parcelas fora do limite da carteira | 422 |
| Primeiro vencimento fora da janela | 422 |
| Parcela abaixo do mínimo | 422 |
| Contrato já possui acordo ativo | 409 |
| Total informado difere do total recalculado (simulação desatualizada) | 409 |

### Efeitos da formalização

Em uma única transação:

1. O acordo é criado, vinculado ao contrato e ao devedor.
2. As parcelas em aberto passam a **renegociadas** e o contrato a **negociado**.
3. É criado um boleto para cada parcela do acordo.
4. O evento é registrado na trilha de auditoria.

Cancelar o contrato quebra o acordo ativo e cancela seus boletos pendentes.

## Boleto

### Código de barras (44 posições, FEBRABAN)

| Posição | Tamanho | Conteúdo |
|---------|---------|----------|
| 1–3 | 3 | Código do banco |
| 4 | 1 | Moeda (`9` = real) |
| 5 | 1 | Dígito verificador geral (módulo 11) |
| 6–9 | 4 | Fator de vencimento |
| 10–19 | 10 | Valor em centavos |
| 20–44 | 25 | Campo livre: agência (4) + carteira (2) + nosso número (11) + conta (7) + `0` |

- **Fator de vencimento**: dias desde 07/10/1997. Ao chegar em 9999 (21/02/2025), reinicia em 1000 no dia seguinte.
- **Linha digitável**: 47 dígitos em cinco campos, com dígitos verificadores módulo 10 nos três primeiros.
- **Nosso número**: identificador sequencial do boleto.
- O código é desenhado em ITF‑25 (intercalado 2 de 5).

### PDF

Contém o recibo do pagador e a ficha de compensação com: beneficiário e CNPJ, agência e código do beneficiário, pagador e CPF/CNPJ, número do contrato, identificador do acordo, parcela, vencimento, valor, nosso número, instruções, linha digitável e código de barras.

Boletos cancelados não podem ser emitidos.

> Os dados do beneficiário (banco `999`, agência, conta) são de demonstração. O boleto segue o leiaute FEBRABAN, mas não é registrado em banco; o registro faz parte de uma etapa futura.
