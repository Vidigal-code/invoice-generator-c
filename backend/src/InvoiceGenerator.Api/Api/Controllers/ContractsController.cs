using InvoiceGenerator.Api.Api.Security;
using InvoiceGenerator.Api.Application.Audit;
using InvoiceGenerator.Api.Application.Common;
using InvoiceGenerator.Api.Application.Contracts;
using InvoiceGenerator.Api.Application.Debt;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InvoiceGenerator.Api.Api.Controllers;

[ApiController]
[Route("api/contracts")]
public sealed class ContractsController(ContractService contracts, DebtService debt) : ControllerBase
{
    /// <summary>Lista os contratos visíveis ao usuário, com busca por número, devedor ou documento.</summary>
    [HttpGet]
    public Task<PagedResponse<ContractResponse>> List(
        [FromQuery] ContractFilter filter,
        [FromQuery] PageRequest page,
        CancellationToken cancellationToken) =>
        contracts.ListAsync(filter, page, cancellationToken);

    /// <summary>Detalha o contrato e suas parcelas.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType<ContractDetailResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<ContractDetailResponse> Get(Guid id, CancellationToken cancellationToken) =>
        contracts.GetAsync(id, cancellationToken);

    /// <summary>Calcula a dívida atualizada das parcelas em aberto, com a memória de cálculo.</summary>
    [HttpGet("{id:guid}/debt")]
    [ProducesResponseType<DebtResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<DebtResponse> GetDebt(Guid id, CancellationToken cancellationToken) =>
        debt.GetAsync(id, cancellationToken);

    /// <summary>Histórico de alterações e acordos do contrato.</summary>
    [HttpGet("{id:guid}/history")]
    [Authorize(Policy = Policies.Admin)]
    public Task<PagedResponse<AuditLogResponse>> GetHistory(
        Guid id,
        [FromQuery] PageRequest page,
        CancellationToken cancellationToken) =>
        contracts.GetHistoryAsync(id, page, cancellationToken);

    [HttpPost]
    [Authorize(Policy = Policies.Admin)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(CreateContractRequest request, CancellationToken cancellationToken)
    {
        var id = await contracts.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id }, new { id });
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = Policies.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update(Guid id, UpdateContractRequest request, CancellationToken cancellationToken)
    {
        await contracts.UpdateAsync(id, request, cancellationToken);
        return NoContent();
    }

    /// <summary>Cancela o contrato e quebra os acordos ativos vinculados.</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Policy = Policies.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        await contracts.CancelAsync(id, cancellationToken);
        return NoContent();
    }
}
