using InvoiceGenerator.Api.Application.Audit;
using InvoiceGenerator.Api.Application.Common;
using InvoiceGenerator.Api.Domain.Common;
using InvoiceGenerator.Api.Domain.Entities;
using InvoiceGenerator.Api.Infrastructure.Persistence;
using InvoiceGenerator.Api.Infrastructure.Time;
using Microsoft.EntityFrameworkCore;

namespace InvoiceGenerator.Api.Application.Contracts;

public sealed class ContractService(
    AppDbContext db,
    ICurrentUser currentUser,
    AuditTrail audit,
    AuditLogService auditLogs,
    BusinessClock clock)
{
    private const string ContractEntity = nameof(Contract);
    private const string NotFoundMessage = "Contrato não encontrado.";

    public Task<PagedResponse<ContractResponse>> ListAsync(
        ContractFilter filter,
        PageRequest page,
        CancellationToken cancellationToken)
    {
        var contracts = db.Contracts.AsNoTracking().VisibleTo(currentUser);

        if (filter.Status is { } status)
        {
            contracts = contracts.Where(c => c.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim();
            var document = BrazilianDocument.OnlyDigits(search);
            contracts = contracts.Where(c =>
                c.ContractNumber.Contains(search)
                || c.DebtorName.Contains(search)
                || (document != string.Empty && c.DebtorDocument.StartsWith(document)));
        }

        return contracts
            .OrderByDescending(c => c.CreatedAt)
            .ThenBy(c => c.ContractNumber)
            .Select(ContractResponse.Projection)
            .ToPagedAsync(page, cancellationToken);
    }

    public async Task<ContractDetailResponse> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var contracts = db.Contracts.AsNoTracking().VisibleTo(currentUser).Where(c => c.Id == id);

        var contract = await contracts.Select(ContractResponse.Projection).SingleOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException(NotFoundMessage);

        var installments = await db.Installments.AsNoTracking()
            .Where(i => i.ContractId == id)
            .OrderBy(i => i.Number)
            .Select(i => new InstallmentResponse(i.Id, i.Number, i.DueDate, i.Amount, i.Status))
            .ToListAsync(cancellationToken);

        return new ContractDetailResponse(contract, installments);
    }

    public async Task<Guid> CreateAsync(CreateContractRequest request, CancellationToken cancellationToken)
    {
        var number = request.ContractNumber.Trim();
        await EnsureNumberIsFreeAsync(number, exceptId: null, cancellationToken);
        await EnsureOwnerExistsAsync(request.OwnerUserId, cancellationToken);

        var contract = new Contract
        {
            ContractNumber = number,
            DebtorName = request.DebtorName.Trim(),
            DebtorDocument = BrazilianDocument.OnlyDigits(request.DebtorDocument),
            Portfolio = request.Portfolio,
            OriginalValue = request.OriginalValue,
            OwnerUserId = request.OwnerUserId,
            CreatedAt = clock.UtcNow
        };

        var amounts = Money.Split(request.OriginalValue, request.InstallmentsCount);
        contract.Installments.AddRange(amounts.Select((amount, index) => new Installment
        {
            Number = index + 1,
            DueDate = request.FirstDueDate.AddMonths(index),
            Amount = amount
        }));

        db.Contracts.Add(contract);
        audit.Record(AuditActions.ContractCreated, ContractEntity, contract.Id.ToString(), new
        {
            contract.ContractNumber,
            contract.Portfolio,
            contract.OriginalValue,
            request.InstallmentsCount
        });
        await db.SaveChangesAsync(cancellationToken);
        return contract.Id;
    }

    public async Task UpdateAsync(Guid id, UpdateContractRequest request, CancellationToken cancellationToken)
    {
        var contract = await db.Contracts.SingleOrDefaultAsync(c => c.Id == id, cancellationToken)
            ?? throw new NotFoundException(NotFoundMessage);

        var number = request.ContractNumber.Trim();
        await EnsureNumberIsFreeAsync(number, exceptId: id, cancellationToken);
        await EnsureOwnerExistsAsync(request.OwnerUserId, cancellationToken);

        var previous = new { contract.ContractNumber, contract.DebtorName, contract.DebtorDocument, contract.OwnerUserId };

        contract.ContractNumber = number;
        contract.DebtorName = request.DebtorName.Trim();
        contract.DebtorDocument = BrazilianDocument.OnlyDigits(request.DebtorDocument);
        contract.OwnerUserId = request.OwnerUserId;

        var current = new { contract.ContractNumber, contract.DebtorName, contract.DebtorDocument, contract.OwnerUserId };
        audit.Record(AuditActions.ContractUpdated, ContractEntity, id.ToString(), new { previous, current });
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task CancelAsync(Guid id, CancellationToken cancellationToken)
    {
        var contract = await db.Contracts
            .Include(c => c.Agreements)
            .ThenInclude(a => a.Billets)
            .AsSplitQuery()
            .SingleOrDefaultAsync(c => c.Id == id, cancellationToken)
            ?? throw new NotFoundException(NotFoundMessage);

        contract.Cancel();
        audit.Record(AuditActions.ContractCancelled, ContractEntity, id.ToString());
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<PagedResponse<AuditLogResponse>> GetHistoryAsync(
        Guid id,
        PageRequest page,
        CancellationToken cancellationToken)
    {
        if (!await db.Contracts.AnyAsync(c => c.Id == id, cancellationToken))
        {
            throw new NotFoundException(NotFoundMessage);
        }

        var filter = new AuditLogFilter { EntityName = ContractEntity, EntityId = id.ToString() };
        return await auditLogs.ListAsync(filter, page, cancellationToken);
    }

    private async Task EnsureNumberIsFreeAsync(string number, Guid? exceptId, CancellationToken cancellationToken)
    {
        if (await db.Contracts.AnyAsync(c => c.ContractNumber == number && c.Id != exceptId, cancellationToken))
        {
            throw new ConflictException("Já existe um contrato com este número.");
        }
    }

    private async Task EnsureOwnerExistsAsync(Guid? ownerUserId, CancellationToken cancellationToken)
    {
        if (ownerUserId is { } id && !await db.Users.AnyAsync(u => u.Id == id, cancellationToken))
        {
            throw new DomainRuleException("O usuário titular informado não existe.");
        }
    }
}
