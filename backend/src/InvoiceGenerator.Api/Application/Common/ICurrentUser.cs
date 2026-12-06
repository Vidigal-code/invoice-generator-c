namespace InvoiceGenerator.Api.Application.Common;

/// <summary>Usuário autenticado da requisição atual.</summary>
public interface ICurrentUser
{
    Guid? Id { get; }

    bool IsAdmin { get; }

    string? IpAddress { get; }
}
