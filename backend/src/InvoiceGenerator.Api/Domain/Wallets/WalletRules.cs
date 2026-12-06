using System.ComponentModel.DataAnnotations;

namespace InvoiceGenerator.Api.Domain.Wallets;

/// <summary>Regras de negócio de uma carteira: atualização da dívida, negociação e emissão de boleto.</summary>
public sealed class WalletRules
{
    /// <summary>Versão das regras, gravada em cada acordo para rastreabilidade.</summary>
    [Required]
    public string RulesVersion { get; init; } = string.Empty;

    /// <summary>Multa (%) aplicada uma única vez sobre o principal da parcela vencida.</summary>
    [Range(0, 100)]
    public decimal PenaltyPercent { get; init; }

    /// <summary>Juros de mora (% ao mês), simples e pro rata die.</summary>
    [Range(0, 100)]
    public decimal MonthlyInterestPercent { get; init; }

    [Range(1, 120)]
    public int MaxInstallments { get; init; }

    [Range(0.01, 1_000_000)]
    public decimal MinInstallmentAmount { get; init; }

    /// <summary>Prazo máximo, em dias corridos, para o vencimento da primeira parcela do acordo.</summary>
    [Range(0, 365)]
    public int MaxDaysToFirstDueDate { get; init; }

    /// <summary>Faixas de desconto sobre encargos, em ordem crescente de quantidade de parcelas.</summary>
    [MinLength(1)]
    public IReadOnlyList<DiscountTier> DiscountTiers { get; init; } = [];

    [Required]
    public BilletIssuer Billet { get; init; } = new();

    public decimal ChargesDiscountPercentFor(int installmentsCount) =>
        DiscountTiers.First(tier => installmentsCount <= tier.MaxInstallments).ChargesDiscountPercent;
}

/// <summary>Desconto (%) sobre multa e juros para acordos com até <see cref="MaxInstallments"/> parcelas.</summary>
public sealed class DiscountTier
{
    [Range(1, 120)]
    public int MaxInstallments { get; init; }

    [Range(0, 100)]
    public decimal ChargesDiscountPercent { get; init; }
}

/// <summary>Dados do beneficiário usados na composição do boleto da carteira.</summary>
public sealed class BilletIssuer
{
    [RegularExpression(@"^\d{3}$")]
    public string BankCode { get; init; } = string.Empty;

    [Required]
    public string BankName { get; init; } = string.Empty;

    [RegularExpression(@"^\d{4}$")]
    public string Agency { get; init; } = string.Empty;

    [RegularExpression(@"^\d{7}$")]
    public string Account { get; init; } = string.Empty;

    [RegularExpression(@"^\d{2}$")]
    public string WalletCode { get; init; } = string.Empty;

    [Required]
    public string BeneficiaryName { get; init; } = string.Empty;

    [Required]
    public string BeneficiaryDocument { get; init; } = string.Empty;

    public string Instructions { get; init; } = string.Empty;
}
