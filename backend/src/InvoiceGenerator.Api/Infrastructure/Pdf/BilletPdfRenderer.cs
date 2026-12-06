using System.Globalization;
using System.Text;
using InvoiceGenerator.Api.Application.Billets;
using InvoiceGenerator.Api.Domain.Billets;
using InvoiceGenerator.Api.Domain.Common;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace InvoiceGenerator.Api.Infrastructure.Pdf;

/// <summary>Desenha o boleto (recibo do pagador + ficha de compensação) em PDF com o QuestPDF.</summary>
public sealed class BilletPdfRenderer
{
    private const float BorderWidth = 0.5f;
    private const float LabelSize = 6;
    private const float ValueSize = 9;
    private const float BarcodeWidthMm = 103;
    private const float BarcodeHeightMm = 13;
    private const float SideColumnWidth = 150;

    private static readonly CultureInfo PtBr = CultureInfo.GetCultureInfo("pt-BR");

    static BilletPdfRenderer() => QuestPDF.Settings.License = LicenseType.Community;

    public byte[] Render(BilletDocument billet) =>
        Document.Create(document => document.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(1.5f, Unit.Centimetre);
            page.DefaultTextStyle(style => style.FontSize(ValueSize));
            page.Content().Column(column =>
            {
                column.Spacing(10);
                column.Item().Element(container => ComposeReceipt(container, billet));
                column.Item().AlignCenter().Text("- - - - - - - - - - - - - - - - - - - - -  corte aqui  - - - - - - - - - - - - - - - - - - - - -")
                    .FontSize(LabelSize).FontColor(Colors.Grey.Darken1);
                column.Item().Element(container => ComposeCompensationSlip(container, billet));
            });
        })).GeneratePdf();

    private static void ComposeReceipt(IContainer container, BilletDocument billet) =>
        container.Column(column =>
        {
            column.Item().Element(c => ComposeHeader(c, billet, "Recibo do Pagador"));
            column.Item().Row(row =>
            {
                row.RelativeItem().Element(c => Field(c, "Beneficiário", BeneficiaryLine(billet)));
                row.ConstantItem(SideColumnWidth).Element(c => Field(c, "Nosso número", OurNumber(billet)));
            });
            column.Item().Row(row =>
            {
                row.RelativeItem().Element(c => Field(c, "Pagador", PayerLine(billet)));
                row.ConstantItem(90).Element(c => Field(c, "Parcela", $"{billet.Number}/{billet.InstallmentsCount}"));
                row.ConstantItem(90).Element(c => Field(c, "Vencimento", Date(billet.DueDate)));
                row.ConstantItem(SideColumnWidth).Element(c => Field(c, "Valor do documento", Currency(billet.Amount), alignRight: true));
            });
            column.Item().Element(c => Field(c, "Contrato / Acordo", $"{billet.ContractNumber} / {billet.AgreementId}"));
        });

    private static void ComposeCompensationSlip(IContainer container, BilletDocument billet) =>
        container.Column(column =>
        {
            column.Item().Element(c => ComposeHeader(c, billet, billet.DigitableLine));
            column.Item().Row(row =>
            {
                row.RelativeItem().Element(c => Field(c, "Local de pagamento", "Pagável em qualquer banco até o vencimento"));
                row.ConstantItem(SideColumnWidth).Element(c => Field(c, "Vencimento", Date(billet.DueDate), alignRight: true));
            });
            column.Item().Row(row =>
            {
                row.RelativeItem().Element(c => Field(c, "Beneficiário", BeneficiaryLine(billet)));
                row.ConstantItem(SideColumnWidth).Element(c => Field(c, "Agência / Código do beneficiário", $"{billet.Issuer.Agency} / {billet.Issuer.Account}", alignRight: true));
            });
            column.Item().Row(row =>
            {
                row.RelativeItem().Element(c => Field(c, "Data do documento", Date(billet.IssueDate)));
                row.RelativeItem(2).Element(c => Field(c, "Nº do documento", $"{billet.ContractNumber}-{billet.Number:D2}"));
                row.RelativeItem().Element(c => Field(c, "Espécie doc.", "DM"));
                row.RelativeItem().Element(c => Field(c, "Aceite", "N"));
                row.ConstantItem(SideColumnWidth).Element(c => Field(c, "Nosso número", OurNumber(billet), alignRight: true));
            });
            column.Item().Row(row =>
            {
                row.RelativeItem().Element(c => Field(c, "Carteira", billet.Issuer.WalletCode));
                row.RelativeItem().Element(c => Field(c, "Espécie", "R$"));
                row.RelativeItem(3).Element(c => Field(c, "Parcela do acordo", $"{billet.Number} de {billet.InstallmentsCount}"));
                row.ConstantItem(SideColumnWidth).Element(c => Field(c, "(=) Valor do documento", Currency(billet.Amount), alignRight: true));
            });
            column.Item().Element(c => Field(c, "Instruções (texto de responsabilidade do beneficiário)", billet.Issuer.Instructions));
            column.Item().Element(c => Field(c, "Pagador", PayerLine(billet)));
            column.Item().PaddingTop(8).Width(BarcodeWidthMm, Unit.Millimetre).Height(BarcodeHeightMm, Unit.Millimetre)
                .Svg(size => BarcodeSvg(billet.Barcode, size.Width, size.Height));
            column.Item().AlignRight().Text("Autenticação mecânica — Ficha de Compensação").FontSize(LabelSize);
        });

    private static void ComposeHeader(IContainer container, BilletDocument billet, string rightText) =>
        container.BorderBottom(1.5f).PaddingBottom(3).Row(row =>
        {
            var bankCode = $"{billet.Issuer.BankCode}-{FebrabanBoleto.BankCodeCheckDigit(billet.Issuer.BankCode)}";
            row.AutoItem().AlignBottom().Text(billet.Issuer.BankName).FontSize(12).Bold();
            row.AutoItem().AlignBottom().PaddingHorizontal(8).Text($"| {bankCode} |").FontSize(13).Bold();
            row.RelativeItem().AlignBottom().AlignRight().Text(rightText).FontSize(10).SemiBold();
        });

    private static void Field(IContainer container, string label, string value, bool alignRight = false) =>
        container.Border(BorderWidth).Padding(3).Column(column =>
        {
            column.Item().Text(label).FontSize(LabelSize).FontColor(Colors.Grey.Darken2);
            var text = alignRight ? column.Item().AlignRight() : column.Item();
            text.Text(value).FontSize(ValueSize).SemiBold();
        });

    /// <summary>Converte os módulos ITF em retângulos SVG ocupando exatamente a área disponível.</summary>
    private static string BarcodeSvg(string barcode, float width, float height)
    {
        var modules = InterleavedTwoOfFive.Encode(barcode);
        var unit = width / modules.Sum();
        var svg = new StringBuilder();
        svg.Append(CultureInfo.InvariantCulture, $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{width:F3}\" height=\"{height:F3}\">");

        var x = 0f;
        for (var i = 0; i < modules.Count; i++)
        {
            var moduleWidth = modules[i] * unit;
            if (i % 2 == 0)
            {
                svg.Append(CultureInfo.InvariantCulture, $"<rect x=\"{x:F3}\" y=\"0\" width=\"{moduleWidth:F3}\" height=\"{height:F3}\" fill=\"#000\"/>");
            }

            x += moduleWidth;
        }

        return svg.Append("</svg>").ToString();
    }

    private static string BeneficiaryLine(BilletDocument billet) =>
        $"{billet.Issuer.BeneficiaryName} — CNPJ {billet.Issuer.BeneficiaryDocument}";

    private static string PayerLine(BilletDocument billet) =>
        $"{billet.DebtorName} — CPF/CNPJ {BrazilianDocument.Format(billet.DebtorDocument)}";

    private static string OurNumber(BilletDocument billet) =>
        string.Create(CultureInfo.InvariantCulture, $"{billet.Issuer.WalletCode}/{billet.OurNumber:D11}");

    private static string Date(DateOnly date) => date.ToString("dd/MM/yyyy", PtBr);

    private static string Currency(decimal amount) => amount.ToString("C", PtBr);
}
