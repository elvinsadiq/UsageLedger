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
        ArgumentException.ThrowIfNullOrWhiteSpace(tenantId);

        var startUtc = periodStartUtc.ToUniversalTime();
        var endUtc = periodEndUtc.ToUniversalTime();

        if (endUtc <= startUtc)
        {
            throw new ArgumentException(
                "periodEndUtc must be greater than periodStartUtc.",
                nameof(periodEndUtc));
        }

        var startTicks = startUtc.UtcTicks;
        var endTicks = endUtc.UtcTicks;

        var metrics = await dbContext.UsageEvents
            .AsNoTracking()
            .Where(x => x.TenantId == tenantId
                && x.OccurredAtUtcTicks >= startTicks
                && x.OccurredAtUtcTicks < endTicks)
            .GroupBy(x => x.MetricCode)
            .OrderBy(g => g.Key)
            .Select(g => new BillableMetricSummary(
                g.Key,
                g.Sum(x => x.Quantity),
                g.Count()))
            .ToListAsync(cancellationToken);

        return new BillableWindowSummary(
            tenantId,
            startUtc,
            endUtc,
            metrics);
    }
}
