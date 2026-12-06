using System.Net;
using System.Net.Http.Json;
using InvoiceGenerator.Api.Application.Admin;
using InvoiceGenerator.Api.Application.Auth;
using InvoiceGenerator.Api.Domain.Enums;

namespace InvoiceGenerator.Api.Tests.Integration;

public sealed class AuthTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Login_opens_a_session_that_identifies_the_user()
    {
        var client = factory.CreateClient();

        var login = await client.LoginAsync(ApiFactory.AdminUsername, ApiFactory.AdminPassword);
        var me = await client.GetAsync("/api/auth/me");

        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        var session = await me.ReadAsync<SessionResponse>();
        Assert.Equal(ApiFactory.AdminUsername, session.Username);
        Assert.Equal(UserRole.Admin, session.Role);
    }

    [Fact]
    public async Task Session_cookie_is_not_readable_by_scripts()
    {
        var login = await factory.CreateClient().LoginAsync(ApiFactory.AdminUsername, ApiFactory.AdminPassword);

        var cookie = Assert.Single(login.Headers.GetValues("Set-Cookie"));
        Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("samesite=strict", cookie, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Wrong_password_is_rejected_without_revealing_details()
    {
        var response = await factory.CreateClient().LoginAsync(ApiFactory.AdminUsername, "errada");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        var problem = await response.ReadProblemAsync();
        Assert.Equal("Credenciais inválidas.", problem.GetProperty("detail").GetString());
    }

    [Fact]
    public async Task Endpoints_require_a_session()
    {
        var response = await factory.CreateClient().GetAsync("/api/contracts");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Logout_ends_the_session()
    {
        var client = await factory.AdminClientAsync();

        var logout = await client.PostAsync("/api/auth/logout", content: null);
        var me = await client.GetAsync("/api/auth/me");

        Assert.Equal(HttpStatusCode.NoContent, logout.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, me.StatusCode);
    }

    [Fact]
    public async Task Weak_password_is_reported_per_field()
    {
        var response = await factory.CreateClient().PostAsJsonAsync(
            "/api/auth/register",
            new RegisterRequest("fraco", "fraco@example.com", "12345678"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.ReadProblemAsync();
        Assert.True(problem.GetProperty("errors").TryGetProperty("Password", out _));
    }

    [Fact]
    public async Task Duplicate_registration_is_a_conflict()
    {
        await factory.UserClientAsync("duplicado");

        var response = await factory.CreateClient().PostAsJsonAsync(
            "/api/auth/register",
            new RegisterRequest("duplicado", "outro@example.com", ApiClient.UserPassword));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Portal_user_cannot_use_admin_endpoints()
    {
        var (client, _) = await factory.UserClientAsync("comum");

        var users = await client.GetAsync("/api/admin/users");
        var auditLogs = await client.GetAsync("/api/admin/audit-logs");

        Assert.Equal(HttpStatusCode.Forbidden, users.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, auditLogs.StatusCode);
    }

    [Fact]
    public async Task Deactivated_user_loses_the_open_session_immediately()
    {
        var admin = await factory.AdminClientAsync();
        var (client, session) = await factory.UserClientAsync("desativado");

        var update = await admin.PutAsJsonAsync(
            $"/api/admin/users/{session.Id}",
            new UpdateUserRequest(session.Username, session.Email, UserRole.User, IsActive: false),
            ApiClient.Json);
        var me = await client.GetAsync("/api/auth/me");

        Assert.Equal(HttpStatusCode.NoContent, update.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, me.StatusCode);
    }

    [Fact]
    public async Task Update_without_the_active_flag_is_rejected_instead_of_deactivating_the_user()
    {
        var admin = await factory.AdminClientAsync();
        var (client, session) = await factory.UserClientAsync("incompleto");

        var update = await admin.PutAsJsonAsync(
            $"/api/admin/users/{session.Id}",
            new { session.Username, session.Email, Role = "User" });
        var me = await client.GetAsync("/api/auth/me");

        Assert.Equal(HttpStatusCode.BadRequest, update.StatusCode);
        Assert.Equal(HttpStatusCode.OK, me.StatusCode);
    }

    [Fact]
    public async Task Admin_cannot_deactivate_the_own_user()
    {
        var admin = await factory.AdminClientAsync();
        var me = await (await admin.GetAsync("/api/auth/me")).ReadAsync<SessionResponse>();

        var response = await admin.PutAsJsonAsync(
            $"/api/admin/users/{me.Id}",
            new UpdateUserRequest(me.Username, me.Email, UserRole.Admin, IsActive: false),
            ApiClient.Json);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
    }

    [Fact]
    public async Task Password_reset_replaces_the_credentials()
    {
        const string newPassword = "Nova#Senha2";
        var admin = await factory.AdminClientAsync();
        var (_, session) = await factory.UserClientAsync("esquecido");

        var reset = await admin.PostAsJsonAsync(
            $"/api/admin/users/{session.Id}/reset-password",
            new ResetPasswordRequest(newPassword));
        var oldLogin = await factory.CreateClient().LoginAsync("esquecido", ApiClient.UserPassword);
        var newLogin = await factory.CreateClient().LoginAsync("esquecido", newPassword);

        Assert.Equal(HttpStatusCode.NoContent, reset.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, oldLogin.StatusCode);
        Assert.Equal(HttpStatusCode.OK, newLogin.StatusCode);
    }
}
