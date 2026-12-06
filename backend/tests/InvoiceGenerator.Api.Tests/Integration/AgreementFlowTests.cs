using System.Globalization;
using System.Net;
using System.Net.Mime;
using System.Text;
using InvoiceGenerator.Api.Application.Agreements;
using InvoiceGenerator.Api.Application.Audit;
using InvoiceGenerator.Api.Application.Common;
using InvoiceGenerator.Api.Application.Contracts;
using InvoiceGenerator.Api.Application.Debt;
using InvoiceGenerator.Api.Domain.Enums;

namespace InvoiceGenerator.Api.Tests.Integration;

/// <summary>
/// Cenário base: contrato de R$ 2.000,00 em 2 parcelas de R$ 1.000,00, vencendo em 16/05/2026 e 16/06/2026.
/// Em 15/06/2026 a primeira está 30 dias vencida: multa 20,00 + juros 10,00; dívida de 2.030,00.
/// </summary>
public sealed class AgreementFlowTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly DateOnly FirstInstallmentDueDate = new(2026, 5, 16);
    private static readonly DateOnly AgreementFirstDueDate = new(2026, 6, 20);

    private static Task<Guid> CreateOverdueContractAsync(HttpClient admin, string number) =>
        admin.CreateContractAsync(number, 2000.00m, 2, FirstInstallmentDueDate);

    [Fact]
    public async Task Debt_shows_the_calculation_memory_and_the_wallet_terms()
    {
        var admin = await factory.AdminClientAsync();
        var contractId = await CreateOverdueContractAsync(admin, "FLOW-DEBT");

        var debt = await (await admin.GetAsync($"/api/contracts/{contractId}/debt")).ReadAsync<DebtResponse>();

        Assert.Equal(ApiFactory.Today, debt.ReferenceDate);
        Assert.Equal(WalletPortfolio.Standard, debt.Portfolio);
        Assert.Equal(
            (2000.00m, 20.00m, 10.00m, 2030.00m),
            (debt.PrincipalAmount, debt.PenaltyAmount, debt.InterestAmount, debt.TotalAmount));
        Assert.Equal([30, 0], debt.Installments.Select(i => i.DaysOverdue));
        Assert.Equal([1030.00m, 1000.00m], debt.Installments.Select(i => i.Total));
        Assert.Equal(12, debt.Terms.MaxInstallments);
        Assert.Equal(ApiFactory.Today.AddDays(10), debt.Terms.MaxFirstDueDate);
    }

    [Fact]
    public async Task Simulation_applies_the_discount_tier_and_changes_nothing()
    {
        var admin = await factory.AdminClientAsync();
        var contractId = await CreateOverdueContractAsync(admin, "FLOW-SIM");

        var response = await admin.SimulateAsync(new AgreementRequest(contractId, 3, AgreementFirstDueDate));
        var simulation = await response.ReadAsync<AgreementSimulationResponse>();
        var contract = await (await admin.GetAsync($"/api/contracts/{contractId}")).ReadAsync<ContractDetailResponse>();

        Assert.Equal(20m, simulation.ChargesDiscountPercent);
        Assert.Equal(6.00m, simulation.DiscountAmount);
        Assert.Equal(2024.00m, simulation.TotalAmount);
        Assert.Equal([674.68m, 674.66m, 674.66m], simulation.Installments.Select(i => i.Amount));
        Assert.Equal(ContractStatus.Active, contract.Contract.Status);
    }

    [Fact]
    public async Task Formalizing_registers_the_agreement_with_one_boleto_per_installment()
    {
        var admin = await factory.AdminClientAsync();
        var contractId = await CreateOverdueContractAsync(admin, "FLOW-OK");

        var response = await admin.FormalizeAsync(new AgreementRequest(contractId, 3, AgreementFirstDueDate, 2024.00m));
        var agreement = await response.ReadAsync<AgreementResponse>();

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(AgreementStatus.Active, agreement.Status);
        Assert.Equal(
            ("FLOW-OK", "Ana Souza Lima", ApiClient.ValidCpf),
            (agreement.ContractNumber, agreement.DebtorName, agreement.DebtorDocument));
        Assert.Equal(
            (2000.00m, 20.00m, 10.00m, 6.00m, 2024.00m),
            (agreement.PrincipalAmount, agreement.PenaltyAmount, agreement.InterestAmount, agreement.DiscountAmount, agreement.TotalAmount));
        Assert.Equal(2, agreement.Items.Count);
        Assert.Equal([1, 2, 3], agreement.Billets.Select(b => b.Number));
        Assert.Equal(
            [new DateOnly(2026, 6, 20), new DateOnly(2026, 7, 20), new DateOnly(2026, 8, 20)],
            agreement.Billets.Select(b => b.DueDate));
        Assert.Equal(agreement.TotalAmount, agreement.Billets.Sum(b => b.Amount));
        Assert.All(
            agreement.Billets,
            billet => Assert.Matches(@"^\d{5}\.\d{5} \d{5}\.\d{6} \d{5}\.\d{6} \d \d{14}$", billet.DigitableLine));
    }

    [Fact]
    public async Task Formalized_contract_becomes_negotiated_and_has_no_open_debt()
    {
        var admin = await factory.AdminClientAsync();
        var contractId = await CreateOverdueContractAsync(admin, "FLOW-STATE");
        await admin.FormalizeAsync(new AgreementRequest(contractId, 1, AgreementFirstDueDate));

        var contract = await (await admin.GetAsync($"/api/contracts/{contractId}")).ReadAsync<ContractDetailResponse>();
        var debt = await (await admin.GetAsync($"/api/contracts/{contractId}/debt")).ReadAsync<DebtResponse>();
        var again = await admin.FormalizeAsync(new AgreementRequest(contractId, 1, AgreementFirstDueDate));

        Assert.Equal(ContractStatus.Negotiated, contract.Contract.Status);
        Assert.All(contract.Installments, i => Assert.Equal(InstallmentStatus.Renegotiated, i.Status));
        Assert.Equal(0m, debt.TotalAmount);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
    }

    [Fact]
    public async Task Stale_simulation_total_is_refused()
    {
        var admin = await factory.AdminClientAsync();
        var contractId = await CreateOverdueContractAsync(admin, "FLOW-STALE");

        var response = await admin.FormalizeAsync(new AgreementRequest(contractId, 3, AgreementFirstDueDate, 1999.99m));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var problem = await response.ReadProblemAsync();
        Assert.Contains("simulação", problem.GetProperty("detail").GetString(), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(13, "2026-06-20")]
    [InlineData(3, "2026-06-26")]
    [InlineData(3, "2026-06-14")]
    public async Task Conditions_outside_the_wallet_rules_are_refused(int installmentsCount, string firstDueDate)
    {
        var admin = await factory.AdminClientAsync();
        var contractId = await CreateOverdueContractAsync(admin, $"FLOW-RULE-{installmentsCount}-{firstDueDate}");
        var dueDate = DateOnly.Parse(firstDueDate, CultureInfo.InvariantCulture);

        var response = await admin.FormalizeAsync(new AgreementRequest(contractId, installmentsCount, dueDate));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        await response.ReadProblemAsync();
    }

    [Fact]
    public async Task Installment_below_the_minimum_is_refused()
    {
        var admin = await factory.AdminClientAsync();
        var contractId = await admin.CreateContractAsync("FLOW-MIN", 300.00m, 1, FirstInstallmentDueDate);

        var response = await admin.SimulateAsync(new AgreementRequest(contractId, 12, AgreementFirstDueDate));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
    }

    [Fact]
    public async Task Agreement_can_be_listed_and_read_back_with_its_boletos()
    {
        var admin = await factory.AdminClientAsync();
        var contractId = await CreateOverdueContractAsync(admin, "FLOW-READ");
        var created = await (await admin.FormalizeAsync(new AgreementRequest(contractId, 2, AgreementFirstDueDate)))
            .ReadAsync<AgreementResponse>();

        var list = await (await admin.GetAsync("/api/agreements?pageSize=100"))
            .ReadAsync<PagedResponse<AgreementSummaryResponse>>();
        var detail = await (await admin.GetAsync($"/api/agreements/{created.Id}")).ReadAsync<AgreementResponse>();

        var summary = Assert.Single(list.Items, a => a.Id == created.Id);
        Assert.Equal(
            ("FLOW-READ", 2, created.TotalAmount),
            (summary.ContractNumber, summary.InstallmentsCount, summary.TotalAmount));
        Assert.Equal(created.Billets, detail.Billets);
        Assert.Equal(created.Items, detail.Items);
    }

    [Fact]
    public async Task Instants_read_from_the_database_are_reported_in_utc()
    {
        var admin = await factory.AdminClientAsync();
        var contractId = await CreateOverdueContractAsync(admin, "FLOW-UTC");
        var created = await (await admin.FormalizeAsync(new AgreementRequest(contractId, 1, AgreementFirstDueDate)))
            .ReadAsync<AgreementResponse>();

        var json = await admin.GetStringAsync($"/api/agreements/{created.Id}");

        using var document = System.Text.Json.JsonDocument.Parse(json);
        Assert.EndsWith("Z", document.RootElement.GetProperty("createdAt").GetString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Boleto_is_delivered_as_a_pdf_file()
    {
        var admin = await factory.AdminClientAsync();
        var contractId = await CreateOverdueContractAsync(admin, "FLOW-PDF");
        var agreement = await (await admin.FormalizeAsync(new AgreementRequest(contractId, 2, AgreementFirstDueDate)))
            .ReadAsync<AgreementResponse>();

        var response = await admin.GetAsync($"/api/billets/{agreement.Billets[0].Id}/pdf");
        var content = await response.Content.ReadAsByteArrayAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(MediaTypeNames.Application.Pdf, response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("boleto-FLOW-PDF-01.pdf", response.Content.Headers.ContentDisposition?.FileNameStar);
        Assert.Equal("%PDF-", Encoding.ASCII.GetString(content, 0, 5));
    }

    [Fact]
    public async Task Cancelling_the_contract_breaks_the_agreement_and_cancels_its_boletos()
    {
        var admin = await factory.AdminClientAsync();
        var contractId = await CreateOverdueContractAsync(admin, "FLOW-CANCEL");
        var agreement = await (await admin.FormalizeAsync(new AgreementRequest(contractId, 2, AgreementFirstDueDate)))
            .ReadAsync<AgreementResponse>();

        var cancel = await admin.DeleteAsync($"/api/contracts/{contractId}");
        var detail = await (await admin.GetAsync($"/api/agreements/{agreement.Id}")).ReadAsync<AgreementResponse>();
        var pdf = await admin.GetAsync($"/api/billets/{agreement.Billets[0].Id}/pdf");

        Assert.Equal(HttpStatusCode.NoContent, cancel.StatusCode);
        Assert.Equal(AgreementStatus.Broken, detail.Status);
        Assert.All(detail.Billets, billet => Assert.Equal(BilletStatus.Cancelled, billet.Status));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, pdf.StatusCode);
    }

    [Fact]
    public async Task Formalization_is_recorded_in_the_contract_history()
    {
        var admin = await factory.AdminClientAsync();
        var contractId = await CreateOverdueContractAsync(admin, "FLOW-AUDIT");
        var agreement = await (await admin.FormalizeAsync(new AgreementRequest(contractId, 1, AgreementFirstDueDate)))
            .ReadAsync<AgreementResponse>();

        var history = await (await admin.GetAsync($"/api/contracts/{contractId}/history"))
            .ReadAsync<PagedResponse<AuditLogResponse>>();

        Assert.Equal(["AgreementFormalized", "ContractCreated"], history.Items.Select(log => log.Action));
        var formalized = history.Items[0];
        Assert.Equal(ApiFactory.AdminUsername, formalized.Username);
        Assert.Contains(agreement.Id.ToString(), formalized.Details, StringComparison.Ordinal);
    }
}
