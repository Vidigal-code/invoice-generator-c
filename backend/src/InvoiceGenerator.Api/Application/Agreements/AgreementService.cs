using InvoiceGenerator.Api.Application.Audit;
using InvoiceGenerator.Api.Application.Common;
using InvoiceGenerator.Api.Application.Debt;
using InvoiceGenerator.Api.Domain.Agreements;
using InvoiceGenerator.Api.Domain.Entities;
using InvoiceGenerator.Api.Domain.Enums;
using InvoiceGenerator.Api.Infrastructure.Persistence;
using InvoiceGenerator.Api.Infrastructure.Time;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace InvoiceGenerator.Api.Application.Agreements;

public sealed partial class AgreementService(
    AppDbContext db,
    ICurrentUser currentUser,
    DebtService debtService,
    IOptions<WalletCatalog> wallets,
    AuditTrail audit,
    BusinessClock clock,
    ILogger<AgreementService> logger)
{
    private const string AlreadyActiveMessage = "Este contrato já possui um acordo ativo.";

    /// <summary>Apura as condições do acordo sem gravar nada.</summary>
    public async Task<AgreementSimulationResponse> SimulateAsync(AgreementRequest request, CancellationToken cancellationToken)
    {
        var source = await debtService.LoadAsync(request.ContractId, forUpdate: false, cancellationToken);
        source.Contract.EnsureNegotiable();
        return AgreementSimulationResponse.From(source, Plan(source, request));
    }

    /// <summary>
    /// Formaliza o acordo: reapura a dívida, valida as condições e grava acordo, boletos,
    /// parcelas renegociadas, situação do contrato e auditoria em uma única transação.
    /// </summary>
    public async Task<AgreementResponse> CreateAsync(AgreementRequest request, CancellationToken cancellationToken)
    {
        var source = await debtService.LoadAsync(request.ContractId, forUpdate: true, cancellationToken);
        var (contract, rules, debt) = source;
        contract.EnsureNegotiable();

        var plan = Plan(source, request);
        if (request.ExpectedTotalAmount is { } expected && expected != plan.TotalAmount)
        {
            throw new ConflictException("Os valores da simulação estão desatualizados. Refaça a simulação.");
        }

        if (await HasActiveAgreementAsync(contract.Id, exceptId: null, cancellationToken))
        {
            throw new ConflictException(AlreadyActiveMessage);
        }

        var agreement = Agreement.Formalize(contract, debt, plan, rules, currentUser.Id, clock.UtcNow);
        db.Agreements.Add(agreement);
        audit.Record(AuditActions.AgreementFormalized, nameof(Contract), contract.Id.ToString(), new
        {
            AgreementId = agreement.Id,
            agreement.ReferenceDate,
            agreement.RulesVersion,
            agreement.PrincipalAmount,
            agreement.PenaltyAmount,
            agreement.InterestAmount,
            agreement.DiscountAmount,
            agreement.TotalAmount,
            InstallmentsCount = plan.Installments.Count
        });

        await SaveAsync(agreement, cancellationToken);
        LogFormalized(logger, agreement.Id, contract.Id, agreement.TotalAmount, plan.Installments.Count);

        return AgreementResponse.From(agreement, contract.ContractNumber, rules.Billet);
    }

    public Task<PagedResponse<AgreementSummaryResponse>> ListAsync(PageRequest page, CancellationToken cancellationToken) =>
        db.Agreements.AsNoTracking()
            .VisibleTo(currentUser)
            .OrderByDescending(a => a.CreatedAt)
            .Select(a => new AgreementSummaryResponse(
                a.Id,
                a.ContractId,
                a.Contract!.ContractNumber,
                a.DebtorName,
                a.Status,
                a.CreatedAt,
                a.TotalAmount,
                a.Billets.Count))
            .ToPagedAsync(page, cancellationToken);

    public async Task<AgreementResponse> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var agreement = await db.Agreements.AsNoTracking()
            .VisibleTo(currentUser)
            .Include(a => a.Contract)
            .Include(a => a.Items)
            .Include(a => a.Billets)
            .AsSplitQuery()
            .SingleOrDefaultAsync(a => a.Id == id, cancellationToken)
            ?? throw new NotFoundException("Acordo não encontrado.");

        var contract = agreement.Contract!;
        return AgreementResponse.From(agreement, contract.ContractNumber, wallets.Value.RulesFor(contract.Portfolio).Billet);
    }

    private AgreementPlan Plan(ContractDebt source, AgreementRequest request) =>
        AgreementPlanner.Plan(source.Debt, source.Rules, request.InstallmentsCount, request.FirstDueDate, clock.Today);

    private Task<bool> HasActiveAgreementAsync(Guid contractId, Guid? exceptId, CancellationToken cancellationToken) =>
        db.Agreements.AnyAsync(
            a => a.ContractId == contractId && a.Status == AgreementStatus.Active && a.Id != exceptId,
            cancellationToken);

    /// <summary>
    /// Duas formalizações simultâneas passam pela verificação prévia; o índice único do banco
    /// rejeita a segunda, que é devolvida como conflito em vez de erro interno.
    /// </summary>
    private async Task SaveAsync(Agreement agreement, CancellationToken cancellationToken)
    {
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            if (await HasActiveAgreementAsync(agreement.ContractId, agreement.Id, cancellationToken))
            {
                throw new ConflictException(AlreadyActiveMessage);
            }

            throw;
        }
    }

    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "Acordo {AgreementId} formalizado para o contrato {ContractId}: total {TotalAmount} em {InstallmentsCount} parcela(s).")]
    private static partial void LogFormalized(
        ILogger logger,
        Guid agreementId,
        Guid contractId,
        decimal totalAmount,
        int installmentsCount);
}
