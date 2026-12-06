namespace InvoiceGenerator.Api.Domain.Billets;

/// <summary>Codificação "Intercalado 2 de 5" (ITF) usada no código de barras do boleto.</summary>
public static class InterleavedTwoOfFive
{
    private const int Narrow = 1;
    private const int Wide = 3;

    private static readonly int[] Start = [Narrow, Narrow, Narrow, Narrow];
    private static readonly int[] Stop = [Wide, Narrow, Narrow];

    private static readonly string[] Patterns =
    [
        "NNWWN", "WNNNW", "NWNNW", "WWNNN", "NNWNW",
        "WNWNN", "NWWNN", "NNNWW", "WNNWN", "NWNWN"
    ];

    /// <summary>
    /// Retorna as larguras dos módulos, alternando barra e espaço e começando por barra.
    /// Em cada par, o primeiro dígito define as barras e o segundo, os espaços.
    /// </summary>
    public static IReadOnlyList<int> Encode(string digits)
    {
        if (digits.Length == 0 || digits.Length % 2 != 0 || !digits.All(char.IsAsciiDigit))
        {
            throw new ArgumentException("O conteúdo deve ter quantidade par de dígitos.", nameof(digits));
        }

        var modules = new List<int>(Start.Length + (digits.Length * 5) + Stop.Length);
        modules.AddRange(Start);

        for (var i = 0; i < digits.Length; i += 2)
        {
            var bars = Patterns[digits[i] - '0'];
            var spaces = Patterns[digits[i + 1] - '0'];
            for (var j = 0; j < bars.Length; j++)
            {
                modules.Add(WidthOf(bars[j]));
                modules.Add(WidthOf(spaces[j]));
            }
        }

        modules.AddRange(Stop);
        return modules;
    }

    private static int WidthOf(char module) => module == 'W' ? Wide : Narrow;
}
