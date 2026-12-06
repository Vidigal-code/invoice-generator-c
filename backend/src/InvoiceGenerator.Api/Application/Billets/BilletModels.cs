using InvoiceGenerator.Api.Domain.Billets;
using InvoiceGenerator.Api.Domain.Entities;
using InvoiceGenerator.Api.Domain.Enums;
using InvoiceGenerator.Api.Domain.Wallets;

namespace InvoiceGenerator.Api.Application.Billets;

public sealed record BilletResponse(
    long Id,
    int Number,
    DateOnly DueDate,
    decimal Amount,
    BilletStatus Status,
    string DigitableLine)
{
    public static BilletResponse From(Billet billet, BilletIssuer issuer)
    {
        var barcode = FebrabanBoleto.BuildBarcode(issuer, billet.Id, billet.DueDate, billet.Amount);
        var digitableLine = FebrabanBoleto.FormatDigitableLine(FebrabanBoleto.ToDigitableLine(barcode));
        return new BilletResponse(billet.Id, billet.Number, billet.DueDate, billet.Amount, billet.Status, digitableLine);
    }
}

/// <summary>Dados já apurados para a impressão do boleto.</summary>
public sealed record BilletDocument(
    BilletIssuer Issuer,
    long OurNumber,
    string ContractNumber,
    Guid AgreementId,
    string DebtorName,
    string DebtorDocument,
    int Number,
    int InstallmentsCount,
    DateOnly IssueDate,
    DateOnly DueDate,
    decimal Amount,
    string Barcode,
    string DigitableLine);

public sealed record BilletPdf(byte[] Content, string FileName);
