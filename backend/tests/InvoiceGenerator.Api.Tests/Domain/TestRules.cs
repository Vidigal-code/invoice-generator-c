using InvoiceGenerator.Api.Domain.Entities;
using InvoiceGenerator.Api.Domain.Wallets;

namespace InvoiceGenerator.Api.Tests.Domain;

internal static class TestRules
{
    public static readonly BilletIssuer Issuer = new()
    {
        BankCode = "999",
        BankName = "Banco Exemplo S.A.",
        Agency = "0001",
        Account = "0012345",
        WalletCode = "17",
        BeneficiaryName = "Banco Exemplo S.A.",
        BeneficiaryDocument = "11.222.333/0001-81"
    };

    public static WalletRules Wallet(decimal minInstallmentAmount = 50m) => new()
    {
        RulesVersion = "test",
        PenaltyPercent = 2m,
        MonthlyInterestPercent = 1m,
        MaxInstallments = 12,
        MinInstallmentAmount = minInstallmentAmount,
        MaxDaysToFirstDueDate = 10,
        DiscountTiers =
        [
            new DiscountTier { MaxInstallments = 1, ChargesDiscountPercent = 50m },
            new DiscountTier { MaxInstallments = 6, ChargesDiscountPercent = 20m },
            new DiscountTier { MaxInstallments = 12, ChargesDiscountPercent = 0m }
        ],
        Billet = Issuer
    };

    public static Installment Installment(int number, string dueDate, decimal amount) => new()
    {
        Number = number,
        DueDate = DateOnly.Parse(dueDate, System.Globalization.CultureInfo.InvariantCulture),
        Amount = amount
    };
}
