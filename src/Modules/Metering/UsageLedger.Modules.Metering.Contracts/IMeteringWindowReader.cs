namespace UsageLedger.Modules.Metering.Contracts;

public interface IMeteringWindowReader
{
    Task<BillableWindowSummary> ReadWindowAsync(
        string tenantId,
        DateTimeOffset periodStartUtc,
        DateTimeOffset periodEndUtc,
        CancellationToken cancellationToken);
}
