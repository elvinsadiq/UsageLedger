namespace UsageLedger.Modules.Metering.Persistence;

internal sealed class UsageEventRecord
{
    public Guid Id { get; init; }

    public required string IdempotencyKey { get; init; }

    public required string TenantId { get; init; }

    public required string MetricCode { get; init; }

    public long Quantity { get; init; }

    public DateTimeOffset OccurredAt { get; init; }

    public long OccurredAtUtcTicks { get; init; }

    public DateTimeOffset RecordedAtUtc { get; init; }
}
