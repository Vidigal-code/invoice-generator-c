using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using InvoiceGenerator.Api.Api.ErrorHandling;
using InvoiceGenerator.Api.Api.Security;
using InvoiceGenerator.Api.Application.Admin;
using InvoiceGenerator.Api.Application.Agreements;
using InvoiceGenerator.Api.Application.Audit;
using InvoiceGenerator.Api.Application.Auth;
using InvoiceGenerator.Api.Application.Billets;
using InvoiceGenerator.Api.Application.Common;
using InvoiceGenerator.Api.Application.Contracts;
using InvoiceGenerator.Api.Application.Debt;
using InvoiceGenerator.Api.Domain.Entities;
using InvoiceGenerator.Api.Domain.Enums;
using InvoiceGenerator.Api.Infrastructure.Pdf;
using InvoiceGenerator.Api.Infrastructure.Persistence;
using InvoiceGenerator.Api.Infrastructure.Time;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace InvoiceGenerator.Api;

public static class DependencyInjection
{
    private const string ConnectionStringName = "Default";

    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddOptions<WalletCatalog>().BindConfiguration(WalletCatalog.SectionName).ValidateOnStart();
        services.AddSingleton<IValidateOptions<WalletCatalog>, WalletCatalogValidator>();

        services.AddScoped<AuditTrail>();
        services.AddScoped<AuditLogService>();
        services.AddScoped<AuthService>();
        services.AddScoped<ContractService>();
        services.AddScoped<DebtService>();
        services.AddScoped<AgreementService>();
        services.AddScoped<BilletService>();
        services.AddScoped<UserAdminService>();
        services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
        return services;
    }

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<DatabaseOptions>().BindConfiguration(DatabaseOptions.SectionName);
        services.AddOptions<AdminSeedOptions>().BindConfiguration(AdminSeedOptions.SectionName).ValidateDataAnnotations();
        services.AddOptions<BusinessClockOptions>().BindConfiguration(BusinessClockOptions.SectionName);

        services.AddDbContext<AppDbContext>(options => options.UseSqlServer(
            configuration.GetConnectionString(ConnectionStringName),
            sqlServer => sqlServer.EnableRetryOnFailure()));

        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<BusinessClock>();
        services.AddSingleton<BilletPdfRenderer>();
        services.AddScoped<DatabaseInitializer>();
        services.AddHealthChecks().AddDbContextCheck<AppDbContext>();
        return services;
    }

    public static IServiceCollection AddApi(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddControllers()
            .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
        services.AddRouting(options => options.LowercaseUrls = true);
        services.AddOpenApi();
        services.AddProblemDetails();
        services.AddExceptionHandler<AppExceptionHandler>();
        services.AddRequestTimeouts();

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, HttpCurrentUser>();

        services.AddSession(configuration);
        services.AddRateLimiting(configuration);
        return services;
    }

    private static void AddSession(this IServiceCollection services, IConfiguration configuration)
    {
        var session = configuration.GetSection(SessionSettings.SectionName).Get<SessionSettings>() ?? new SessionSettings();

        var dataProtection = services.AddDataProtection();
        if (!string.IsNullOrWhiteSpace(session.DataProtectionKeysPath))
        {
            dataProtection.PersistKeysToFileSystem(new DirectoryInfo(session.DataProtectionKeysPath));
        }

        services.AddScoped<SessionCookieEvents>();
        services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.Cookie.Name = SessionSettings.CookieName;
                options.Cookie.HttpOnly = true;
                options.Cookie.SameSite = SameSiteMode.Strict;
                options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
                options.ExpireTimeSpan = TimeSpan.FromMinutes(session.IdleTimeoutMinutes);
                options.SlidingExpiration = true;
                options.EventsType = typeof(SessionCookieEvents);
            });

        services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build())
            .AddPolicy(Policies.Admin, policy => policy.RequireRole(nameof(UserRole.Admin)));
    }

    private static void AddRateLimiting(this IServiceCollection services, IConfiguration configuration)
    {
        var limits = configuration.GetSection(RateLimitingOptions.SectionName).Get<RateLimitingOptions>()
            ?? new RateLimitingOptions();
        var window = TimeSpan.FromSeconds(limits.WindowSeconds);

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(
                context => FixedWindowPerClient(context, limits.PermitLimit, window));
            options.AddPolicy(
                RateLimitingOptions.AuthPolicy,
                context => FixedWindowPerClient(context, limits.AuthPermitLimit, window));
        });
    }

    private static RateLimitPartition<string> FixedWindowPerClient(HttpContext context, int permitLimit, TimeSpan window) =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions { PermitLimit = permitLimit, Window = window });
}
