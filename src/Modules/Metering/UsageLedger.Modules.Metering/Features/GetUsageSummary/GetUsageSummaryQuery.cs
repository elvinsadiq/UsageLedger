using UsageLedger.BuildingBlocks.Slices;

namespace UsageLedger.Modules.Metering.Features.GetUsageSummary;

public sealed record GetUsageSummaryQuery(
    string TenantId,
    DateTimeOffset From,
    DateTimeOffset To) : IQuery<UsageSummaryResponse>;

public sealed record UsageMetricTotals(
    string MetricCode,
    long TotalQuantity,
    int EventCount);

public sealed record UsageSummaryResponse(
    string TenantId,
    DateTimeOffset FromUtc,
    DateTimeOffset ToUtc,
    IReadOnlyList<UsageMetricTotals> Metrics);
