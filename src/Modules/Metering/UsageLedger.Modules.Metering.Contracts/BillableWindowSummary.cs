namespace UsageLedger.Modules.Metering.Contracts;

public sealed record BillableWindowSummary(
    string TenantId,
    DateTimeOffset PeriodStartUtc,
    DateTimeOffset PeriodEndUtc,
    IReadOnlyList<BillableMetricSummary> Metrics);
