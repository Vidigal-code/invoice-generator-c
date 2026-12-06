using InvoiceGenerator.Api.Domain.Common;
using InvoiceGenerator.Api.Domain.Entities;
using InvoiceGenerator.Api.Domain.Enums;

namespace InvoiceGenerator.Api.Infrastructure.Persistence;

/// <summary>Contratos fictícios da carteira de cobrança, com parcelas vencidas e a vencer.</summary>
internal static class DemoData
{
    public static IReadOnlyList<Contract> Contracts(DateOnly today, DateTime createdAt) =>
    [
        Contract("CT-2026-0001", "Ana Souza Lima", "52998224725", 2100.00m, 6, today.AddDays(-95), createdAt),
        Contract("CT-2026-0002", "Bruno Carvalho Dias", "39053344705", 2400.00m, 3, today.AddDays(-50), createdAt),
        Contract("CT-2026-0003", "Carla Mendes Rocha", "11144477735", 900.00m, 2, today.AddDays(-20), createdAt),
        Contract("CT-2026-0004", "Padaria Estrela Ltda", "11222333000181", 12000.00m, 10, today.AddDays(-200), createdAt)
    ];

    private static Contract Contract(
        string number,
        string debtorName,
        string debtorDocument,
        decimal value,
        int installments,
        DateOnly firstDueDate,
        DateTime createdAt)
    {
        var contract = new Contract
        {
            ContractNumber = number,
            DebtorName = debtorName,
            DebtorDocument = debtorDocument,
            Portfolio = WalletPortfolio.Standard,
            OriginalValue = value,
            CreatedAt = createdAt
        };

        contract.Installments.AddRange(Money.Split(value, installments).Select((amount, index) => new Installment
        {
            Number = index + 1,
            DueDate = firstDueDate.AddMonths(index),
            Amount = amount
        }));

        return contract;
    }
}
