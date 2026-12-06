namespace InvoiceGenerator.Api.Domain.Common;

/// <summary>Validação e formatação de CPF (11 dígitos) e CNPJ numérico (14 dígitos).</summary>
public static class BrazilianDocument
{
    private const int CpfLength = 11;
    private const int CnpjLength = 14;

    private static readonly int[] CnpjFirstWeights = [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
    private static readonly int[] CnpjSecondWeights = [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];

    public static string OnlyDigits(string? value) =>
        string.IsNullOrEmpty(value) ? string.Empty : string.Concat(value.Where(char.IsAsciiDigit));

    public static bool IsValid(string? value)
    {
        var digits = OnlyDigits(value);
        if (digits.Distinct().Count() <= 1)
        {
            return false;
        }

        return digits.Length switch
        {
            CpfLength => IsValidCpf(digits),
            CnpjLength => IsValidCnpj(digits),
            _ => false
        };
    }

    public static string Format(string? value)
    {
        var digits = OnlyDigits(value);
        return digits.Length switch
        {
            CpfLength => $"{digits[..3]}.{digits[3..6]}.{digits[6..9]}-{digits[9..]}",
            CnpjLength => $"{digits[..2]}.{digits[2..5]}.{digits[5..8]}/{digits[8..12]}-{digits[12..]}",
            _ => digits
        };
    }

    private static bool IsValidCpf(string digits)
    {
        var first = CpfCheckDigit(digits, length: 9);
        var second = CpfCheckDigit(digits, length: 10);
        return digits[9] - '0' == first && digits[10] - '0' == second;
    }

    private static int CpfCheckDigit(string digits, int length)
    {
        var sum = 0;
        for (var i = 0; i < length; i++)
        {
            sum += (digits[i] - '0') * (length + 1 - i);
        }

        return ToCheckDigit(sum);
    }

    private static bool IsValidCnpj(string digits) =>
        digits[12] - '0' == CnpjCheckDigit(digits, CnpjFirstWeights)
        && digits[13] - '0' == CnpjCheckDigit(digits, CnpjSecondWeights);

    private static int CnpjCheckDigit(string digits, int[] weights)
    {
        var sum = 0;
        for (var i = 0; i < weights.Length; i++)
        {
            sum += (digits[i] - '0') * weights[i];
        }

        return ToCheckDigit(sum);
    }

    private static int ToCheckDigit(int sum)
    {
        var remainder = sum % 11;
        return remainder < 2 ? 0 : 11 - remainder;
    }
}
