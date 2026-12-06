using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace InvoiceGenerator.Api.Infrastructure.Persistence;

/// <summary>
/// Os instantes são gravados em UTC. O banco não guarda o tipo do <see cref="DateTime"/>,
/// então a leitura o restaura para que a API serialize o valor com o sufixo "Z".
/// </summary>
public sealed class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
    value => value,
    value => DateTime.SpecifyKind(value, DateTimeKind.Utc));
