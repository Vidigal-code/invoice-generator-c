using System.ComponentModel.DataAnnotations;
using InvoiceGenerator.Api.Domain.Common;

namespace InvoiceGenerator.Api.Application.Common;

/// <summary>Exige CPF ou CNPJ com dígitos verificadores válidos.</summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public sealed class BrazilianDocumentAttribute : ValidationAttribute
{
    public BrazilianDocumentAttribute() => ErrorMessage = "CPF ou CNPJ inválido.";

    public override bool IsValid(object? value) => value is null || BrazilianDocument.IsValid(value as string);
}

/// <summary>Exige senha com 8+ caracteres, maiúscula, minúscula, número e caractere especial.</summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public sealed class StrongPasswordAttribute : ValidationAttribute
{
    private const int MinLength = 8;
    private const int MaxLength = 128;

    public StrongPasswordAttribute() =>
        ErrorMessage = "A senha deve ter no mínimo 8 caracteres, com maiúscula, minúscula, número e caractere especial.";

    public override bool IsValid(object? value) =>
        value is null
        || (value is string password
            && password.Length is >= MinLength and <= MaxLength
            && password.Any(char.IsUpper)
            && password.Any(char.IsLower)
            && password.Any(char.IsDigit)
            && password.Any(c => !char.IsLetterOrDigit(c)));
}
