namespace UsageLedger.Modules.Metering.Contracts;

public sealed record BillableMetricSummary(
    string MetricCode,
    long TotalQuantity,
    int EventCount);
