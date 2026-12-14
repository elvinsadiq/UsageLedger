using Microsoft.EntityFrameworkCore;
using UsageLedger.Modules.Metering.Contracts;
using UsageLedger.Modules.Metering.Persistence;

namespace UsageLedger.Modules.Metering.Features.ReadBillableWindow;

internal sealed class MeteringWindowReader(MeteringDbContext dbContext) : IMeteringWindowReader
{
    public async Task<BillableWindowSummary> ReadWindowAsync(
        string tenantId,
        DateTimeOffset periodStartUtc,
        DateTimeOffset periodEndUtc,
        CancellationToken cancellationToken)
    {
        var events = await dbContext.UsageEvents
            .AsNoTracking()
            .Where(x => x.TenantId == tenantId)
            .ToListAsync(cancellationToken);

        var metrics = events
            .Where(x => x.OccurredAt >= periodStartUtc && x.OccurredAt < periodEndUtc)
            .GroupBy(x => x.MetricCode, StringComparer.Ordinal)
            .Select(g => new BillableMetricSummary(
                g.Key,
                g.Sum(x => x.Quantity),
                g.Count()))
            .OrderBy(x => x.MetricCode, StringComparer.Ordinal)
            .ToList();

        return new BillableWindowSummary(
            tenantId,
            periodStartUtc.ToUniversalTime(),
            periodEndUtc.ToUniversalTime(),
            metrics);
    }
}
