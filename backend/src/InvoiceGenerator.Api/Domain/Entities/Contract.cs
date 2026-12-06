using InvoiceGenerator.Api.Domain.Common;
using InvoiceGenerator.Api.Domain.Enums;

namespace InvoiceGenerator.Api.Domain.Entities;

public sealed class Contract
{
    public Guid Id { get; init; } = Guid.CreateVersion7();

    public required string ContractNumber { get; set; }

    public required string DebtorName { get; set; }

    public required string DebtorDocument { get; set; }

    public WalletPortfolio Portfolio { get; init; }

    public ContractStatus Status { get; private set; } = ContractStatus.Active;

    public decimal OriginalValue { get; init; }

    /// <summary>Usuário (devedor) que acessa o contrato no portal; nulo = apenas administradores.</summary>
    public Guid? OwnerUserId { get; set; }

    public User? OwnerUser { get; init; }

    public DateTime CreatedAt { get; init; }

    public List<Installment> Installments { get; init; } = [];

    public List<Agreement> Agreements { get; init; } = [];

    public void EnsureNegotiable()
    {
        if (Status != ContractStatus.Active)
        {
            throw new DomainRuleException("O contrato não está apto à negociação.");
        }
    }

    public void MarkNegotiated() => Status = ContractStatus.Negotiated;

    /// <summary>Cancela o contrato e quebra os acordos ativos vinculados.</summary>
    public void Cancel()
    {
        if (Status == ContractStatus.Cancelled)
        {
            throw new DomainRuleException("O contrato já está cancelado.");
        }

        Status = ContractStatus.Cancelled;
        foreach (var agreement in Agreements.Where(a => a.Status == AgreementStatus.Active))
        {
            agreement.Break();
        }
    }
}
