using System.Globalization;
using InvoiceGenerator.Api.Domain.Wallets;

namespace InvoiceGenerator.Api.Domain.Billets;

/// <summary>
/// Código de barras (44 posições) e linha digitável (47 posições) no padrão FEBRABAN de cobrança.
/// Campo livre da carteira: agência (4) + carteira (2) + nosso número (11) + conta (7) + zero (1).
/// </summary>
public static class FebrabanBoleto
{
    public const int BarcodeLength = 44;

    private const string RealCurrencyCode = "9";
    private const int FirstFactor = 1000;
    private const int LastFactor = 9999;
    private const int FactorCycle = LastFactor - FirstFactor + 1;
    private const decimal MaxAmount = 99_999_999.99m;
    private const long MaxOurNumber = 99_999_999_999;

    private static readonly DateOnly FactorBaseDate = new(1997, 10, 7);

    public static string BuildBarcode(BilletIssuer issuer, long ourNumber, DateOnly dueDate, decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(ourNumber);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(ourNumber, MaxOurNumber);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(amount, MaxAmount);

        var freeField = string.Concat(
            issuer.Agency,
            issuer.WalletCode,
            ourNumber.ToString("D11", CultureInfo.InvariantCulture),
            issuer.Account,
            "0");

        var factor = DueFactor(dueDate).ToString("D4", CultureInfo.InvariantCulture);
        var value = decimal.ToInt64(amount * 100m).ToString("D10", CultureInfo.InvariantCulture);
        var withoutCheckDigit = string.Concat(issuer.BankCode, RealCurrencyCode, factor, value, freeField);
        var checkDigit = Modulo11(withoutCheckDigit);

        return string.Concat(issuer.BankCode, RealCurrencyCode, checkDigit, factor, value, freeField);
    }

    /// <summary>Converte o código de barras na linha digitável, sem máscara (47 dígitos).</summary>
    public static string ToDigitableLine(string barcode)
    {
        if (barcode.Length != BarcodeLength || !barcode.All(char.IsAsciiDigit))
        {
            throw new ArgumentException("O código de barras deve ter 44 dígitos.", nameof(barcode));
        }

        var freeField = barcode[19..];
        var field1 = barcode[..4] + freeField[..5];
        var field2 = freeField[5..15];
        var field3 = freeField[15..];

        return string.Concat(
            field1, Modulo10(field1),
            field2, Modulo10(field2),
            field3, Modulo10(field3),
            barcode[4],
            barcode[5..19]);
    }

    /// <summary>Aplica a máscara de exibição: AAAAA.AAAAA BBBBB.BBBBBB CCCCC.CCCCCC D EEEEEEEEEEEEEE.</summary>
    public static string FormatDigitableLine(string digitableLine) =>
        $"{digitableLine[..5]}.{digitableLine[5..10]} " +
        $"{digitableLine[10..15]}.{digitableLine[15..21]} " +
        $"{digitableLine[21..26]}.{digitableLine[26..32]} " +
        $"{digitableLine[32]} {digitableLine[33..]}";

    /// <summary>Fator de vencimento: dias desde 07/10/1997, reiniciando em 1000 após 9999 (22/02/2025).</summary>
    public static int DueFactor(DateOnly dueDate)
    {
        var days = dueDate.DayNumber - FactorBaseDate.DayNumber;
        ArgumentOutOfRangeException.ThrowIfLessThan(days, FirstFactor, nameof(dueDate));

        return days <= LastFactor ? days : FirstFactor + ((days - LastFactor - 1) % FactorCycle);
    }

    /// <summary>Dígito do código do banco exibido no cabeçalho do boleto (ex.: 001-9).</summary>
    public static int BankCodeCheckDigit(string bankCode)
    {
        var remainder = WeightedSum(bankCode) % 11;
        return remainder < 2 ? 0 : 11 - remainder;
    }

    private static int Modulo10(string digits)
    {
        var sum = 0;
        var weight = 2;
        for (var i = digits.Length - 1; i >= 0; i--)
        {
            var product = (digits[i] - '0') * weight;
            sum += (product / 10) + (product % 10);
            weight = weight == 2 ? 1 : 2;
        }

        return (10 - (sum % 10)) % 10;
    }

    private static int Modulo11(string digits)
    {
        var result = 11 - (WeightedSum(digits) % 11);
        return result is 0 or 10 or 11 ? 1 : result;
    }

    private static int WeightedSum(string digits)
    {
        var sum = 0;
        var weight = 2;
        for (var i = digits.Length - 1; i >= 0; i--)
        {
            sum += (digits[i] - '0') * weight;
            weight = weight == 9 ? 2 : weight + 1;
        }

        return sum;
    }
}
