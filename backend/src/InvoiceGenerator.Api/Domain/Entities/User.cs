using InvoiceGenerator.Api.Domain.Enums;

namespace InvoiceGenerator.Api.Domain.Entities;

public sealed class User
{
    public Guid Id { get; init; } = Guid.CreateVersion7();

    public required string Username { get; set; }

    public required string Email { get; set; }

    public string PasswordHash { get; set; } = string.Empty;

    public UserRole Role { get; set; } = UserRole.User;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; init; }
}
