using UsageLedger.BuildingBlocks.Slices;

namespace UsageLedger.Modules.Metering.Features.IngestUsageEvent;

public sealed record IngestUsageEventCommand(
    string IdempotencyKey,
    string TenantId,
    string MetricCode,
    long Quantity,
    DateTimeOffset OccurredAt) : ICommand<IngestUsageEventResponse>;

public sealed record IngestUsageEventResponse(
    Guid EventId,
    string IdempotencyKey,
    bool Deduplicated,
    DateTimeOffset RecordedAtUtc);
