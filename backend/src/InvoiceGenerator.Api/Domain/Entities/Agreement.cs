using InvoiceGenerator.Api.Domain.Agreements;
using InvoiceGenerator.Api.Domain.Debt;
using InvoiceGenerator.Api.Domain.Enums;
using InvoiceGenerator.Api.Domain.Wallets;

namespace InvoiceGenerator.Api.Domain.Entities;

/// <summary>
/// Acordo formalizado. Guarda a fotografia da dívida e das regras aplicadas,
/// para que os valores negociados sejam sempre rastreáveis.
/// </summary>
public sealed class Agreement
{
    private Agreement()
    {
    }

    public Guid Id { get; private init; } = Guid.CreateVersion7();

    public Guid ContractId { get; private init; }

    public Contract? Contract { get; private init; }

    public AgreementStatus Status { get; private set; } = AgreementStatus.Active;

    public DateTime CreatedAt { get; private init; }

    public Guid? CreatedByUserId { get; private init; }

    public string DebtorName { get; private init; } = string.Empty;

    public string DebtorDocument { get; private init; } = string.Empty;

    public DateOnly ReferenceDate { get; private init; }

    public string RulesVersion { get; private init; } = string.Empty;

    public decimal PenaltyPercent { get; private init; }

    public decimal MonthlyInterestPercent { get; private init; }

    public decimal ChargesDiscountPercent { get; private init; }

    public decimal PrincipalAmount { get; private init; }

    public decimal PenaltyAmount { get; private init; }

    public decimal InterestAmount { get; private init; }

    public decimal DiscountAmount { get; private init; }

    public decimal TotalAmount { get; private init; }

    public List<AgreementItem> Items { get; private init; } = [];

    public List<Billet> Billets { get; private init; } = [];

    /// <summary>Formaliza o acordo: vincula contrato e devedor, renegocia as parcelas e gera um boleto por parcela.</summary>
    public static Agreement Formalize(
        Contract contract,
        DebtCalculation debt,
        AgreementPlan plan,
        WalletRules rules,
        Guid? createdByUserId,
        DateTime createdAt)
    {
        contract.EnsureNegotiable();

        var agreement = new Agreement
        {
            ContractId = contract.Id,
            Contract = contract,
            CreatedAt = createdAt,
            CreatedByUserId = createdByUserId,
            DebtorName = contract.DebtorName,
            DebtorDocument = contract.DebtorDocument,
            ReferenceDate = debt.ReferenceDate,
            RulesVersion = rules.RulesVersion,
            PenaltyPercent = rules.PenaltyPercent,
            MonthlyInterestPercent = rules.MonthlyInterestPercent,
            ChargesDiscountPercent = plan.ChargesDiscountPercent,
            PrincipalAmount = debt.PrincipalAmount,
            PenaltyAmount = debt.PenaltyAmount,
            InterestAmount = debt.InterestAmount,
            DiscountAmount = plan.DiscountAmount,
            TotalAmount = plan.TotalAmount
        };

        agreement.Items.AddRange(debt.Installments.Select(AgreementItem.From));
        agreement.Billets.AddRange(plan.Installments.Select(Billet.From));

        var negotiated = debt.Installments.Select(item => item.InstallmentId).ToHashSet();
        foreach (var installment in contract.Installments.Where(i => negotiated.Contains(i.Id)))
        {
            installment.MarkRenegotiated();
        }

        contract.MarkNegotiated();
        return agreement;
    }

    public void Break()
    {
        Status = AgreementStatus.Broken;
        foreach (var billet in Billets.Where(b => b.Status == BilletStatus.Pending))
        {
            billet.Cancel();
        }
    }
}
