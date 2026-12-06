using System.Net;
using InvoiceGenerator.Api.Application.Agreements;
using InvoiceGenerator.Api.Application.Common;
using InvoiceGenerator.Api.Application.Contracts;

namespace InvoiceGenerator.Api.Tests.Integration;

public sealed class AccessControlTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly DateOnly FirstDueDate = new(2026, 5, 16);
    private static readonly DateOnly AgreementFirstDueDate = new(2026, 6, 20);

    [Fact]
    public async Task Portal_user_lists_only_the_contracts_they_hold()
    {
        var admin = await factory.AdminClientAsync();
        var (owner, session) = await factory.UserClientAsync("titular-lista");
        var ownId = await admin.CreateContractAsync("ACL-OWN", 1000.00m, 1, FirstDueDate, session.Id);
        await admin.CreateContractAsync("ACL-OTHER", 1000.00m, 1, FirstDueDate);

        var list = await (await owner.GetAsync("/api/contracts?pageSize=100")).ReadAsync<PagedResponse<ContractResponse>>();

        var contract = Assert.Single(list.Items);
        Assert.Equal(ownId, contract.Id);
    }

    [Fact]
    public async Task Contract_of_another_debtor_is_reported_as_not_found()
    {
        var admin = await factory.AdminClientAsync();
        var (intruder, _) = await factory.UserClientAsync("intruso");
        var contractId = await admin.CreateContractAsync("ACL-HIDDEN", 2000.00m, 2, FirstDueDate);
        var negotiatedId = await admin.CreateContractAsync("ACL-HIDDEN-AGREEMENT", 1000.00m, 1, FirstDueDate);
        var agreement = await (await admin.FormalizeAsync(new AgreementRequest(negotiatedId, 1, AgreementFirstDueDate)))
            .ReadAsync<AgreementResponse>();

        var responses = new[]
        {
            await intruder.GetAsync($"/api/contracts/{contractId}"),
            await intruder.GetAsync($"/api/contracts/{contractId}/debt"),
            await intruder.SimulateAsync(new AgreementRequest(contractId, 1, AgreementFirstDueDate)),
            await intruder.FormalizeAsync(new AgreementRequest(contractId, 1, AgreementFirstDueDate)),
            await intruder.GetAsync($"/api/agreements/{agreement.Id}"),
            await intruder.GetAsync($"/api/billets/{agreement.Billets[0].Id}/pdf")
        };

        Assert.All(responses, response => Assert.Equal(HttpStatusCode.NotFound, response.StatusCode));
    }

    [Fact]
    public async Task Holder_negotiates_the_own_contract_and_downloads_the_boleto()
    {
        var admin = await factory.AdminClientAsync();
        var (owner, session) = await factory.UserClientAsync("titular-acordo");
        var contractId = await admin.CreateContractAsync("ACL-FLOW", 1000.00m, 1, FirstDueDate, session.Id);

        var created = await owner.FormalizeAsync(new AgreementRequest(contractId, 2, AgreementFirstDueDate));
        var agreement = await created.ReadAsync<AgreementResponse>();
        var pdf = await owner.GetAsync($"/api/billets/{agreement.Billets[0].Id}/pdf");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(HttpStatusCode.OK, pdf.StatusCode);
    }

    [Fact]
    public async Task Only_administrators_manage_contracts()
    {
        var admin = await factory.AdminClientAsync();
        var (user, session) = await factory.UserClientAsync("sem-permissao");
        var contractId = await admin.CreateContractAsync("ACL-ADMIN", 1000.00m, 1, FirstDueDate, session.Id);

        var history = await user.GetAsync($"/api/contracts/{contractId}/history");
        var cancel = await user.DeleteAsync($"/api/contracts/{contractId}");

        Assert.Equal(HttpStatusCode.Forbidden, history.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, cancel.StatusCode);
    }
}
