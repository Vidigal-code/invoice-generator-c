using System.Net;
using System.Net.Http.Json;
using InvoiceGenerator.Api.Application.Common;
using InvoiceGenerator.Api.Application.Contracts;
using InvoiceGenerator.Api.Domain.Enums;

namespace InvoiceGenerator.Api.Tests.Integration;

public sealed class ContractAdminTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly DateOnly FirstDueDate = new(2026, 7, 10);

    private static CreateContractRequest Request(string number, string document = ApiClient.ValidCpf) =>
        new(number, "Bruno Carvalho Dias", document, WalletPortfolio.Standard, 1000.00m, 3, FirstDueDate, null);

    [Fact]
    public async Task Contract_is_created_with_equal_monthly_installments()
    {
        var admin = await factory.AdminClientAsync();

        var contractId = await admin.CreateContractAsync("ADM-NEW", 1000.00m, 3, FirstDueDate);
        var detail = await (await admin.GetAsync($"/api/contracts/{contractId}")).ReadAsync<ContractDetailResponse>();

        Assert.Equal(WalletPortfolio.Standard, detail.Contract.Portfolio);
        Assert.Equal([333.34m, 333.33m, 333.33m], detail.Installments.Select(i => i.Amount));
        Assert.Equal(
            [new DateOnly(2026, 7, 10), new DateOnly(2026, 8, 10), new DateOnly(2026, 9, 10)],
            detail.Installments.Select(i => i.DueDate));
    }

    [Fact]
    public async Task Invalid_debtor_document_is_reported_per_field()
    {
        var admin = await factory.AdminClientAsync();

        var response = await admin.PostAsJsonAsync("/api/contracts", Request("ADM-CPF", "12345678900"), ApiClient.Json);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.ReadProblemAsync();
        Assert.True(problem.GetProperty("errors").TryGetProperty("DebtorDocument", out _));
    }

    [Fact]
    public async Task Duplicate_contract_number_is_a_conflict()
    {
        var admin = await factory.AdminClientAsync();
        await admin.PostAsJsonAsync("/api/contracts", Request("ADM-DUP"), ApiClient.Json);

        var response = await admin.PostAsJsonAsync("/api/contracts", Request("ADM-DUP"), ApiClient.Json);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Theory]
    [InlineData("ADM-SEARCH")]
    [InlineData("Bruno Carvalho")]
    [InlineData("529.982")]
    public async Task Contracts_are_found_by_number_debtor_or_document(string term)
    {
        var admin = await factory.AdminClientAsync();
        var number = $"ADM-SEARCH-{term.Length}";
        await admin.PostAsJsonAsync("/api/contracts", Request(number), ApiClient.Json);

        var list = await (await admin.GetAsync($"/api/contracts?search={Uri.EscapeDataString(term)}&pageSize=100"))
            .ReadAsync<PagedResponse<ContractResponse>>();

        Assert.Contains(list.Items, contract => contract.ContractNumber == number);
    }

    [Fact]
    public async Task Update_changes_the_debtor_data_and_assigns_the_holder()
    {
        var admin = await factory.AdminClientAsync();
        var (_, session) = await factory.UserClientAsync("novo-titular");
        var contractId = await admin.CreateContractAsync("ADM-EDIT", 1000.00m, 1, FirstDueDate);

        var update = await admin.PutAsJsonAsync(
            $"/api/contracts/{contractId}",
            new UpdateContractRequest("ADM-EDIT-2", "Carla Mendes Rocha", "11.222.333/0001-81", session.Id));
        var detail = await (await admin.GetAsync($"/api/contracts/{contractId}")).ReadAsync<ContractDetailResponse>();

        Assert.Equal(HttpStatusCode.NoContent, update.StatusCode);
        Assert.Equal(
            ("ADM-EDIT-2", "Carla Mendes Rocha", "11222333000181", "novo-titular"),
            (detail.Contract.ContractNumber, detail.Contract.DebtorName, detail.Contract.DebtorDocument, detail.Contract.OwnerUsername));
    }

    [Fact]
    public async Task Page_size_above_the_limit_is_rejected()
    {
        var admin = await factory.AdminClientAsync();

        var response = await admin.GetAsync("/api/contracts?pageSize=101");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Api_responses_carry_security_headers()
    {
        var admin = await factory.AdminClientAsync();

        var response = await admin.GetAsync("/api/contracts");

        Assert.Equal("nosniff", Assert.Single(response.Headers.GetValues("X-Content-Type-Options")));
        Assert.Equal("DENY", Assert.Single(response.Headers.GetValues("X-Frame-Options")));
    }
}
