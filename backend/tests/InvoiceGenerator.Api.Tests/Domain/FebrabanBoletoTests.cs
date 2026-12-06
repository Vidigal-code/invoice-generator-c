using InvoiceGenerator.Api.Domain.Billets;

namespace InvoiceGenerator.Api.Tests.Domain;

public sealed class FebrabanBoletoTests
{
    /// <summary>Exemplo público de boleto do Banco do Brasil, usado como referência externa do padrão.</summary>
    private const string ReferenceBarcode = "00193373700000001000500940144816060680935031";

    [Fact]
    public void Digitable_line_matches_the_reference_boleto()
    {
        var line = FebrabanBoleto.ToDigitableLine(ReferenceBarcode);

        Assert.Equal("00190500954014481606906809350314337370000000100", line);
        Assert.Equal("00190.50095 40144.816069 06809.350314 3 37370000000100", FebrabanBoleto.FormatDigitableLine(line));
    }

    [Fact]
    public void Barcode_carries_bank_currency_check_digit_due_factor_amount_and_free_field()
    {
        var barcode = FebrabanBoleto.BuildBarcode(TestRules.Issuer, ourNumber: 42, new DateOnly(2026, 6, 20), 460.18m);

        Assert.Equal("99992148300000460180001170000000004200123450", barcode);
        Assert.Equal("99990001117000000000342001234501214830000046018", FebrabanBoleto.ToDigitableLine(barcode));
    }

    [Theory]
    [InlineData("2000-07-03", 1000)]
    [InlineData("2025-02-21", 9999)]
    [InlineData("2025-02-22", 1000)]
    [InlineData("2026-06-20", 1483)]
    public void Due_factor_restarts_at_1000_after_9999(string dueDate, int expected) =>
        Assert.Equal(
            expected,
            FebrabanBoleto.DueFactor(DateOnly.Parse(dueDate, System.Globalization.CultureInfo.InvariantCulture)));

    [Theory]
    [InlineData("001", 9)]
    [InlineData("237", 2)]
    [InlineData("341", 7)]
    public void Bank_code_check_digit_matches_known_banks(string bankCode, int expected) =>
        Assert.Equal(expected, FebrabanBoleto.BankCodeCheckDigit(bankCode));

    [Theory]
    [InlineData("123")]
    [InlineData("0019337370000000100050094014481606068093503X")]
    public void Digitable_line_requires_a_44_digit_barcode(string barcode) =>
        Assert.Throws<ArgumentException>(() => FebrabanBoleto.ToDigitableLine(barcode));

    [Theory]
    [InlineData(0, 10.00)]
    [InlineData(1, 0.00)]
    [InlineData(1, 100000000.00)]
    public void Barcode_rejects_values_that_do_not_fit_the_layout(long ourNumber, decimal amount) =>
        Assert.Throws<ArgumentOutOfRangeException>(
            () => FebrabanBoleto.BuildBarcode(TestRules.Issuer, ourNumber, new DateOnly(2026, 6, 20), amount));
}
