namespace UsageLedger.Modules.Invoicing.Persistence;

internal sealed class TariffRecord
{
    public Guid Id { get; init; }

    public required string MetricCode { get; init; }

    public long UnitPriceMinorUnits { get; set; }

    public long UnitSize { get; set; }

    public required string Currency { get; set; }

    public DateTimeOffset UpdatedAtUtc { get; set; }
}
