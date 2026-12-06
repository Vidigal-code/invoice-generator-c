using System.ComponentModel.DataAnnotations;

namespace InvoiceGenerator.Api.Api.Security;

public sealed class RateLimitingOptions
{
    public const string SectionName = "RateLimiting";
    public const string AuthPolicy = "auth";

    /// <summary>Requisições por IP, por janela, em toda a API.</summary>
    [Range(1, int.MaxValue)]
    public int PermitLimit { get; init; } = 300;

    /// <summary>Requisições por IP, por janela, nos endpoints de login e cadastro.</summary>
    [Range(1, int.MaxValue)]
    public int AuthPermitLimit { get; init; } = 10;

    [Range(1, 3600)]
    public int WindowSeconds { get; init; } = 60;
}

public sealed class SessionSettings
{
    public const string SectionName = "Session";
    public const string CookieName = "igc.session";

    [Range(1, 1440)]
    public int IdleTimeoutMinutes { get; init; } = 120;

    /// <summary>Diretório persistente das chaves de proteção do cookie; vazio = chaves em memória.</summary>
    public string DataProtectionKeysPath { get; init; } = string.Empty;
}
