namespace InvoiceGenerator.Api.Domain.Debt;

/// <summary>Memória de cálculo da dívida de um contrato em uma data de referência.</summary>
public sealed record DebtCalculation(DateOnly ReferenceDate, IReadOnlyList<InstallmentDebt> Installments)
{
    public decimal PrincipalAmount => Installments.Sum(i => i.Principal);

    public decimal PenaltyAmount => Installments.Sum(i => i.Penalty);

    public decimal InterestAmount => Installments.Sum(i => i.Interest);

    public decimal ChargesAmount => PenaltyAmount + InterestAmount;

    public decimal TotalAmount => PrincipalAmount + ChargesAmount;
}

/// <summary>Atualização de uma parcela em aberto: principal, multa e juros de mora.</summary>
public sealed record InstallmentDebt(
    Guid InstallmentId,
    int Number,
    DateOnly DueDate,
    decimal Principal,
    int DaysOverdue,
    decimal Penalty,
    decimal Interest)
{
    public decimal Total => Principal + Penalty + Interest;
}
