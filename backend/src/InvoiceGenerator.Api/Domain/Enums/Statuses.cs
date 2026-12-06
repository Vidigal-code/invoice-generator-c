namespace InvoiceGenerator.Api.Domain.Enums;

public enum ContractStatus
{
    Active = 1,
    Negotiated = 2,
    Closed = 3,
    Cancelled = 4
}

public enum InstallmentStatus
{
    Open = 1,
    Paid = 2,
    Renegotiated = 3
}

public enum AgreementStatus
{
    Active = 1,
    Completed = 2,
    Broken = 3
}

public enum BilletStatus
{
    Pending = 1,
    Paid = 2,
    Cancelled = 3
}

public enum UserRole
{
    User = 1,
    Admin = 2
}
