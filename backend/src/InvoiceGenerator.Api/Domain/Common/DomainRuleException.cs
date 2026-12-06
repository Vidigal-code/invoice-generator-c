namespace InvoiceGenerator.Api.Domain.Common;

/// <summary>Violação de uma regra de negócio; a mensagem é segura para exibir ao usuário.</summary>
public sealed class DomainRuleException(string message) : Exception(message);
