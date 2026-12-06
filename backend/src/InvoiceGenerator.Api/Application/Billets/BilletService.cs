using System.Globalization;
using InvoiceGenerator.Api.Application.Common;
using InvoiceGenerator.Api.Domain.Billets;
using InvoiceGenerator.Api.Domain.Common;
using InvoiceGenerator.Api.Domain.Enums;
using InvoiceGenerator.Api.Infrastructure.Pdf;
using InvoiceGenerator.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace InvoiceGenerator.Api.Application.Billets;

public sealed class BilletService(
    AppDbContext db,
    ICurrentUser currentUser,
    IOptions<WalletCatalog> wallets,
    BilletPdfRenderer renderer)
{
    /// <summary>Gera o PDF do boleto a partir dos dados gravados do acordo.</summary>
    public async Task<BilletPdf> GetPdfAsync(long billetId, CancellationToken cancellationToken)
    {
        var data = await db.Billets.AsNoTracking()
            .VisibleTo(currentUser)
            .Where(b => b.Id == billetId)
            .Select(b => new
            {
                Billet = b,
                b.Agreement!.DebtorName,
                b.Agreement.DebtorDocument,
                b.Agreement.CreatedAt,
                b.Agreement.Contract!.ContractNumber,
                b.Agreement.Contract.Portfolio,
                InstallmentsCount = b.Agreement.Billets.Count
            })
            .SingleOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException("Boleto não encontrado.");

        var billet = data.Billet;
        if (billet.Status == BilletStatus.Cancelled)
        {
            throw new DomainRuleException("Este boleto foi cancelado e não pode mais ser emitido.");
        }

        var issuer = wallets.Value.RulesFor(data.Portfolio).Billet;
        var barcode = FebrabanBoleto.BuildBarcode(issuer, billet.Id, billet.DueDate, billet.Amount);
        var document = new BilletDocument(
            issuer,
            billet.Id,
            data.ContractNumber,
            billet.AgreementId,
            data.DebtorName,
            data.DebtorDocument,
            billet.Number,
            data.InstallmentsCount,
            DateOnly.FromDateTime(data.CreatedAt),
            billet.DueDate,
            billet.Amount,
            barcode,
            FebrabanBoleto.FormatDigitableLine(FebrabanBoleto.ToDigitableLine(barcode)));

        var fileName = string.Create(CultureInfo.InvariantCulture, $"boleto-{data.ContractNumber}-{billet.Number:D2}.pdf");
        return new BilletPdf(renderer.Render(document), fileName);
    }
}
