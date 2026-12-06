using System.Net.Mime;
using InvoiceGenerator.Api.Application.Billets;
using Microsoft.AspNetCore.Mvc;

namespace InvoiceGenerator.Api.Api.Controllers;

[ApiController]
[Route("api/billets")]
public sealed class BilletsController(BilletService billets) : ControllerBase
{
    /// <summary>Emite o boleto da parcela do acordo em PDF.</summary>
    [HttpGet("{id:long}/pdf")]
    [Produces(MediaTypeNames.Application.Pdf)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<FileContentResult> GetPdf(long id, CancellationToken cancellationToken)
    {
        var pdf = await billets.GetPdfAsync(id, cancellationToken);
        return File(pdf.Content, MediaTypeNames.Application.Pdf, pdf.FileName);
    }
}
