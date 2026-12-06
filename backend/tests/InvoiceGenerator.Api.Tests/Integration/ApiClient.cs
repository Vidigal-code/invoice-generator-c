using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using InvoiceGenerator.Api.Application.Agreements;
using InvoiceGenerator.Api.Application.Auth;
using InvoiceGenerator.Api.Application.Contracts;
using InvoiceGenerator.Api.Domain.Enums;

namespace InvoiceGenerator.Api.Tests.Integration;

/// <summary>Passos de uso da API compartilhados pelos testes.</summary>
internal static class ApiClient
{
    public const string ValidCpf = "52998224725";
    public const string UserPassword = "Senha#Forte1";

    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    public static async Task<T> ReadAsync<T>(this HttpResponseMessage response)
    {
        var body = await response.Content.ReadFromJsonAsync<T>(Json);
        return body ?? throw new InvalidOperationException("Resposta sem corpo.");
    }

    public static async Task<JsonElement> ReadProblemAsync(this HttpResponseMessage response)
    {
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        return await response.ReadAsync<JsonElement>();
    }

    public static async Task<HttpClient> AdminClientAsync(this ApiFactory factory)
    {
        var client = factory.CreateClient();
        var response = await client.LoginAsync(ApiFactory.AdminUsername, ApiFactory.AdminPassword);
        response.EnsureSuccessStatusCode();
        return client;
    }

    /// <summary>Cadastra um usuário do portal e devolve um cliente já autenticado com ele.</summary>
    public static async Task<(HttpClient Client, SessionResponse Session)> UserClientAsync(
        this ApiFactory factory,
        string username)
    {
        var client = factory.CreateClient();
        var register = await client.PostAsJsonAsync(
            "/api/auth/register",
            new RegisterRequest(username, $"{username}@example.com", UserPassword));
        register.EnsureSuccessStatusCode();

        var login = await client.LoginAsync(username, UserPassword);
        login.EnsureSuccessStatusCode();
        return (client, await login.ReadAsync<SessionResponse>());
    }

    public static Task<HttpResponseMessage> LoginAsync(this HttpClient client, string login, string password) =>
        client.PostAsJsonAsync("/api/auth/login", new LoginRequest(login, password));

    /// <summary>Cria um contrato com parcelas mensais iguais a partir do primeiro vencimento.</summary>
    public static async Task<Guid> CreateContractAsync(
        this HttpClient admin,
        string number,
        decimal value,
        int installments,
        DateOnly firstDueDate,
        Guid? ownerUserId = null)
    {
        var request = new CreateContractRequest(
            number,
            "Ana Souza Lima",
            ValidCpf,
            WalletPortfolio.Standard,
            value,
            installments,
            firstDueDate,
            ownerUserId);

        var response = await admin.PostAsJsonAsync("/api/contracts", request, Json);
        response.EnsureSuccessStatusCode();
        return (await response.ReadAsync<JsonElement>()).GetProperty("id").GetGuid();
    }

    public static Task<HttpResponseMessage> SimulateAsync(this HttpClient client, AgreementRequest request) =>
        client.PostAsJsonAsync("/api/agreements/simulation", request, Json);

    public static Task<HttpResponseMessage> FormalizeAsync(this HttpClient client, AgreementRequest request) =>
        client.PostAsJsonAsync("/api/agreements", request, Json);
}
