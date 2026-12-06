using Microsoft.Extensions.Options;

namespace InvoiceGenerator.Api.Infrastructure.Time;

public sealed class BusinessClockOptions
{
    public const string SectionName = "BusinessClock";

    /// <summary>Fuso horário (IANA) que define o "dia de hoje" para cálculo e vencimentos.</summary>
    public string TimeZoneId { get; init; } = "America/Sao_Paulo";
}

/// <summary>Relógio do negócio: instante em UTC para registros e data local para regras de vencimento.</summary>
public sealed class BusinessClock(TimeProvider timeProvider, IOptions<BusinessClockOptions> options)
{
    private readonly TimeZoneInfo _timeZone = TimeZoneInfo.FindSystemTimeZoneById(options.Value.TimeZoneId);

    public DateTime UtcNow => timeProvider.GetUtcNow().UtcDateTime;

    public DateOnly Today => DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(timeProvider.GetUtcNow(), _timeZone).DateTime);
}
