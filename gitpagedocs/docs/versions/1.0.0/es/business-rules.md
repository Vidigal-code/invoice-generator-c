# Reglas de negocio

Reglas de la cartera de cobranza aplicadas por la API. Todos los parámetros están en `Wallets:Standard` en `appsettings.json` y pueden sobrescribirse con variables de entorno.

## Parámetros de la cartera

| Parámetro | Valor por defecto | Clave |
|-----------|-------------------|-------|
| Versión de las reglas | `2026.1` | `RulesVersion` |
| Multa por atraso | 2% del principal | `PenaltyPercent` |
| Intereses de mora | 1% al mes, simples, prorrateados por día | `MonthlyInterestPercent` |
| Máximo de cuotas del acuerdo | 12 | `MaxInstallments` |
| Cuota mínima | R$ 50,00 | `MinInstallmentAmount` |
| Plazo para el primer vencimiento | hasta 10 días | `MaxDaysToFirstDueDate` |
| Descuento sobre los cargos | al contado 50%; hasta 6 cuotas 20%; hasta 12 cuotas 0% | `DiscountTiers` |

La configuración se valida al iniciar: la aplicación no arranca con reglas incoherentes.

## Cálculo de la deuda

Entran en el cálculo solo las cuotas **abiertas** del contrato. Para cada una:

```text
días de atraso = máximo(0, fecha de referencia − vencimiento)
multa          = principal × 2%                    (solo si hay atraso)
intereses      = principal × 1% ÷ 30 × días de atraso
total          = principal + multa + intereses
```

- La multa y los intereses se redondean a centavos **en cada cuota** (medio centavo redondea hacia arriba).
- La deuda del contrato es la suma de las cuotas ya redondeadas.
- La fecha de referencia es el día actual en la zona horaria `America/Sao_Paulo`.

### Ejemplo

Cuota de R$ 1.000,00 vencida hace 30 días:

| Componente | Cuenta | Valor |
|------------|--------|-------|
| Principal | — | R$ 1.000,00 |
| Multa | 1.000,00 × 2% | R$ 20,00 |
| Intereses | 1.000,00 × 1% ÷ 30 × 30 | R$ 10,00 |
| **Total** | | **R$ 1.030,00** |

### Trazabilidad

La respuesta del cálculo trae, para cada cuota, principal, días de atraso, multa, intereses y total, además de la versión y los porcentajes de las reglas. Al formalizar un acuerdo, esa memoria se guarda junto con él y ya no cambia, aunque cambien las reglas.

## Acuerdo

### Condiciones

- **Cantidad de cuotas**: de 1 hasta el máximo de la cartera.
- **Vencimiento de la primera cuota**: desde hoy hasta hoy + 10 días. Las demás vencen el mismo día de los meses siguientes.

### Valores

```text
cargos    = multa + intereses
descuento = cargos × porcentaje del tramo
total     = principal + cargos − descuento
```

El total se divide en cuotas iguales; la diferencia de centavos queda en la primera. La suma de las cuotas siempre es igual al total.

### Validaciones

| Regla | Respuesta |
|-------|-----------|
| Contrato inexistente o de otro titular | 404 |
| El contrato no está activo o no tiene cuotas abiertas | 422 |
| Cuotas fuera del límite de la cartera | 422 |
| Primer vencimiento fuera de la ventana | 422 |
| Cuota por debajo del mínimo | 422 |
| El contrato ya tiene un acuerdo activo | 409 |
| El total informado difiere del total recalculado (simulación desactualizada) | 409 |

### Efectos de la formalización

En una única transacción:

1. Se crea el acuerdo, vinculado al contrato y al deudor.
2. Las cuotas abiertas pasan a **renegociadas** y el contrato a **negociado**.
3. Se crea un boleto por cada cuota del acuerdo.
4. El evento se registra en el registro de auditoría.

Cancelar el contrato rompe el acuerdo activo y cancela sus boletos pendientes.

## Boleto

### Código de barras (44 posiciones, FEBRABAN)

| Posición | Tamaño | Contenido |
|----------|--------|-----------|
| 1–3 | 3 | Código del banco |
| 4 | 1 | Moneda (`9` = real) |
| 5 | 1 | Dígito verificador general (módulo 11) |
| 6–9 | 4 | Factor de vencimiento |
| 10–19 | 10 | Valor en centavos |
| 20–44 | 25 | Campo libre: agencia (4) + cartera (2) + nuestro número (11) + cuenta (7) + `0` |

- **Factor de vencimiento**: días desde el 07/10/1997. Al llegar a 9999 (21/02/2025), se reinicia en 1000 al día siguiente.
- **Línea digitable**: 47 dígitos en cinco campos, con dígitos verificadores módulo 10 en los tres primeros.
- **Nuestro número** (*nosso número*): identificador secuencial del boleto.
- El código se dibuja en ITF‑25 (intercalado 2 de 5).

### PDF

Contiene el recibo del pagador y la ficha de compensación con: beneficiario y CNPJ, agencia y código del beneficiario, pagador y CPF/CNPJ, número del contrato, identificador del acuerdo, cuota, vencimiento, valor, nuestro número, instrucciones, línea digitable y código de barras.

Los boletos cancelados no pueden emitirse.

> Los datos del beneficiario (banco `999`, agencia, cuenta) son de demostración. El boleto sigue el diseño FEBRABAN, pero no se registra en un banco; el registro forma parte de una etapa futura.
