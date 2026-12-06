using System.ComponentModel.DataAnnotations;
using InvoiceGenerator.Api.Domain.Enums;
using InvoiceGenerator.Api.Domain.Wallets;
using Microsoft.Extensions.Options;

namespace InvoiceGenerator.Api.Application.Common;

/// <summary>Regras por carteira, carregadas da seção de configuração "Wallets".</summary>
public sealed class WalletCatalog : Dictionary<WalletPortfolio, WalletRules>
{
    public const string SectionName = "Wallets";

    public WalletRules RulesFor(WalletPortfolio portfolio) =>
        TryGetValue(portfolio, out var rules)
            ? rules
            : throw new InvalidOperationException($"Carteira '{portfolio}' sem regras configuradas.");
}

/// <summary>Impede a subida da aplicação com regras de carteira ausentes ou inconsistentes.</summary>
public sealed class WalletCatalogValidator : IValidateOptions<WalletCatalog>
{
    public ValidateOptionsResult Validate(string? name, WalletCatalog options)
    {
        var failures = Enum.GetValues<WalletPortfolio>().SelectMany(portfolio => Validate(portfolio, options)).ToList();
        return failures.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(failures);
    }

    private static List<string> Validate(WalletPortfolio portfolio, WalletCatalog catalog)
    {
        if (!catalog.TryGetValue(portfolio, out var rules))
        {
            return [$"Wallets:{portfolio} não configurada."];
        }

        var results = new List<ValidationResult>();
        Validator.TryValidateObject(rules, new ValidationContext(rules), results, validateAllProperties: true);
        Validator.TryValidateObject(rules.Billet, new ValidationContext(rules.Billet), results, validateAllProperties: true);
        foreach (var tier in rules.DiscountTiers)
        {
            Validator.TryValidateObject(tier, new ValidationContext(tier), results, validateAllProperties: true);
        }

        var failures = results.Select(result => $"Wallets:{portfolio}: {result.ErrorMessage}").ToList();
        if (!TiersCoverAllPlans(rules))
        {
            failures.Add($"Wallets:{portfolio}: DiscountTiers deve estar em ordem crescente e cobrir MaxInstallments.");
        }

        return failures;
    }

    private static bool TiersCoverAllPlans(WalletRules rules)
    {
        var limits = rules.DiscountTiers.Select(tier => tier.MaxInstallments).ToList();
        return limits.Count > 0
            && limits.SequenceEqual(limits.Order().Distinct())
            && limits[^1] >= rules.MaxInstallments;
    }
}
