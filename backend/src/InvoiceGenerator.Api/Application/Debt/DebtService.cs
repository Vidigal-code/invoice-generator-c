using InvoiceGenerator.Api.Application.Common;
using InvoiceGenerator.Api.Domain.Debt;
using InvoiceGenerator.Api.Infrastructure.Persistence;
using InvoiceGenerator.Api.Infrastructure.Time;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace InvoiceGenerator.Api.Application.Debt;

public sealed class DebtService(
    AppDbContext db,
    ICurrentUser currentUser,
    IOptions<WalletCatalog> wallets,
    BusinessClock clock)
{
    public async Task<DebtResponse> GetAsync(Guid contractId, CancellationToken cancellationToken) =>
        DebtResponse.From(await LoadAsync(contractId, forUpdate: false, cancellationToken));

    /// <summary>
    /// Carrega o contrato visível ao usuário e apura a dívida das parcelas em aberto na data de hoje.
    /// Com <paramref name="forUpdate"/>, as entidades ficam rastreadas para a formalização do acordo.
    /// </summary>
    public async Task<ContractDebt> LoadAsync(Guid contractId, bool forUpdate, CancellationToken cancellationToken)
    {
        var contracts = db.Contracts.VisibleTo(currentUser).Include(c => c.Installments).AsQueryable();
        if (!forUpdate)
        {
            contracts = contracts.AsNoTracking();
        }

        var contract = await contracts.SingleOrDefaultAsync(c => c.Id == contractId, cancellationToken)
            ?? throw new NotFoundException("Contrato não encontrado.");

        var rules = wallets.Value.RulesFor(contract.Portfolio);
        var debt = DebtCalculator.Calculate(contract.Installments, rules, clock.Today);
        return new ContractDebt(contract, rules, debt);
    }
}
