namespace InvoiceGenerator.Api.Application.Common;

/// <summary>Recurso inexistente ou não visível para o usuário atual (HTTP 404).</summary>
public sealed class NotFoundException(string message) : Exception(message);

/// <summary>Conflito com o estado atual do recurso (HTTP 409).</summary>
public sealed class ConflictException(string message) : Exception(message);
