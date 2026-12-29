namespace UsageLedger.Modules.Invoicing.Persistence;

internal sealed class InvoiceRecord
{
    public Guid Id { get; init; }

    public required string TenantId { get; init; }

    public DateTimeOffset PeriodStartUtc { get; init; }

    public DateTimeOffset PeriodEndUtc { get; init; }

    public long PeriodStartUtcTicks { get; init; }

    public long PeriodEndUtcTicks { get; init; }

    public required string Currency { get; init; }

    public InvoiceStatus Status { get; set; }

    public long TotalAmountMinorUnits { get; init; }

    public DateTimeOffset CreatedAtUtc { get; init; }

    public DateTimeOffset? FinalizedAtUtc { get; set; }

    public List<InvoiceLineRecord> Lines { get; } = [];
}
