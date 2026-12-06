using InvoiceGenerator.Api.Domain.Entities;

namespace InvoiceGenerator.Api.Application.Common;

/// <summary>Regra única de acesso: administradores veem tudo; usuários, apenas os contratos de que são titulares.</summary>
public static class VisibilityExtensions
{
    public static IQueryable<Contract> VisibleTo(this IQueryable<Contract> contracts, ICurrentUser user)
    {
        if (user.IsAdmin)
        {
            return contracts;
        }

        var userId = user.Id ?? Guid.Empty;
        return contracts.Where(contract => contract.OwnerUserId == userId);
    }

    public static IQueryable<Agreement> VisibleTo(this IQueryable<Agreement> agreements, ICurrentUser user)
    {
        if (user.IsAdmin)
        {
            return agreements;
        }

        var userId = user.Id ?? Guid.Empty;
        return agreements.Where(agreement => agreement.Contract!.OwnerUserId == userId);
    }

    public static IQueryable<Billet> VisibleTo(this IQueryable<Billet> billets, ICurrentUser user)
    {
        if (user.IsAdmin)
        {
            return billets;
        }

        var userId = user.Id ?? Guid.Empty;
        return billets.Where(billet => billet.Agreement!.Contract!.OwnerUserId == userId);
    }
}
