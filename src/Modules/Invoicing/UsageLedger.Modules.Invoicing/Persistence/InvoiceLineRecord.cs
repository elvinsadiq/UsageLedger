namespace UsageLedger.Modules.Invoicing.Persistence;

internal sealed class InvoiceLineRecord
{
    public Guid Id { get; init; }

    public Guid InvoiceId { get; init; }

    public required string MetricCode { get; init; }

    public long TotalQuantity { get; init; }

    public long UnitSize { get; init; }

    public long UnitPriceMinorUnits { get; init; }

    public long LineAmountMinorUnits { get; init; }
}
