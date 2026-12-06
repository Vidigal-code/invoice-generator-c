using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using System.Linq.Expressions;
using InvoiceGenerator.Api.Application.Common;
using InvoiceGenerator.Api.Domain.Entities;
using InvoiceGenerator.Api.Domain.Enums;

namespace InvoiceGenerator.Api.Application.Contracts;

public sealed record ContractResponse(
    Guid Id,
    string ContractNumber,
    string DebtorName,
    string DebtorDocument,
    WalletPortfolio Portfolio,
    ContractStatus Status,
    decimal OriginalValue,
    Guid? OwnerUserId,
    string? OwnerUsername,
    DateTime CreatedAt)
{
    public static readonly Expression<Func<Contract, ContractResponse>> Projection = contract => new ContractResponse(
        contract.Id,
        contract.ContractNumber,
        contract.DebtorName,
        contract.DebtorDocument,
        contract.Portfolio,
        contract.Status,
        contract.OriginalValue,
        contract.OwnerUserId,
        contract.OwnerUser == null ? null : contract.OwnerUser.Username,
        contract.CreatedAt);
}

public sealed record InstallmentResponse(Guid Id, int Number, DateOnly DueDate, decimal Amount, InstallmentStatus Status);

public sealed record ContractDetailResponse(ContractResponse Contract, IReadOnlyList<InstallmentResponse> Installments);

public sealed record ContractFilter
{
    [StringLength(100)]
    public string? Search { get; init; }

    public ContractStatus? Status { get; init; }
}

public sealed record CreateContractRequest(
    [Required, StringLength(50)] string ContractNumber,
    [Required, StringLength(200)] string DebtorName,
    [Required, BrazilianDocument] string DebtorDocument,
    [property: JsonRequired][EnumDataType(typeof(WalletPortfolio))] WalletPortfolio Portfolio,
    [property: JsonRequired][Range(0.01, 99_999_999.99)] decimal OriginalValue,
    [property: JsonRequired][Range(1, 120)] int InstallmentsCount,
    [property: JsonRequired] DateOnly FirstDueDate,
    Guid? OwnerUserId);

public sealed record UpdateContractRequest(
    [Required, StringLength(50)] string ContractNumber,
    [Required, StringLength(200)] string DebtorName,
    [Required, BrazilianDocument] string DebtorDocument,
    Guid? OwnerUserId);
