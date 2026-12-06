using InvoiceGenerator.Api.Application.Agreements;
using InvoiceGenerator.Api.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace InvoiceGenerator.Api.Api.Controllers;

[ApiController]
[Route("api/agreements")]
public sealed class AgreementsController(AgreementService agreements) : ControllerBase
{
    /// <summary>Lista os acordos visíveis ao usuário, do mais recente para o mais antigo.</summary>
    [HttpGet]
    public Task<PagedResponse<AgreementSummaryResponse>> List(
        [FromQuery] PageRequest page,
        CancellationToken cancellationToken) =>
        agreements.ListAsync(page, cancellationToken);

    /// <summary>Detalha o acordo: memória de cálculo, regras aplicadas e boletos.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType<AgreementResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<AgreementResponse> Get(Guid id, CancellationToken cancellationToken) =>
        agreements.GetAsync(id, cancellationToken);

    /// <summary>Simula as condições do acordo (desconto, total, parcelas e vencimentos) sem gravar.</summary>
    [HttpPost("simulation")]
    [ProducesResponseType<AgreementSimulationResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<AgreementSimulationResponse> Simulate(AgreementRequest request, CancellationToken cancellationToken) =>
        agreements.SimulateAsync(request, cancellationToken);

    /// <summary>Formaliza o acordo e gera um boleto por parcela.</summary>
    [HttpPost]
    [ProducesResponseType<AgreementResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Create(AgreementRequest request, CancellationToken cancellationToken)
    {
        var agreement = await agreements.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = agreement.Id }, agreement);
    }
}
