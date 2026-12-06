namespace InvoiceGenerator.Api.Domain.Common;

/// <summary>Regras únicas de arredondamento monetário (centavos, meio para cima).</summary>
public static class Money
{
    private const int Cents = 2;

    public static decimal Round(decimal value) => Math.Round(value, Cents, MidpointRounding.AwayFromZero);

    public static decimal Truncate(decimal value) => Math.Truncate(value * 100m) / 100m;

    public static decimal PercentOf(decimal amount, decimal percent) => Round(amount * percent / 100m);

    /// <summary>
    /// Divide um total em parcelas iguais truncadas ao centavo; a diferença de arredondamento
    /// entra na primeira parcela, de modo que a soma é sempre exatamente o total.
    /// </summary>
    public static IReadOnlyList<decimal> Split(decimal total, int parts)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(parts, 1);

        var baseAmount = Truncate(total / parts);
        var amounts = Enumerable.Repeat(baseAmount, parts).ToArray();
        amounts[0] += total - (baseAmount * parts);
        return amounts;
    }
}
