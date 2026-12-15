using Microsoft.EntityFrameworkCore;
using UsageLedger.BuildingBlocks.Results;
using UsageLedger.BuildingBlocks.Slices;
using UsageLedger.Modules.Metering.Persistence;

namespace UsageLedger.Modules.Metering.Features.GetUsageSummary;

internal sealed class GetUsageSummaryHandler(MeteringDbContext dbContext)
    : IQueryHandler<GetUsageSummaryQuery, UsageSummaryResponse>
{
    public async Task<Result<UsageSummaryResponse>> HandleAsync(
        GetUsageSummaryQuery query,
        CancellationToken cancellationToken)
    {
        var fromUtc = query.From.ToUniversalTime();
        var toUtc = query.To.ToUniversalTime();
        var fromTicks = fromUtc.UtcTicks;
        var toTicks = toUtc.UtcTicks;

        // Filter and aggregate via integer UTC ticks so SQLite uses the composite index directly.
        var metrics = await dbContext.UsageEvents
            .AsNoTracking()
            .Where(x => x.TenantId == query.TenantId
                && x.OccurredAtUtcTicks >= fromTicks
                && x.OccurredAtUtcTicks < toTicks)
            .GroupBy(x => x.MetricCode)
            .OrderBy(g => g.Key)
            .Select(g => new UsageMetricTotals(
                g.Key,
                g.Sum(x => x.Quantity),
                g.Count()))
            .ToListAsync(cancellationToken);

        return Result.Success(new UsageSummaryResponse(
            query.TenantId,
            fromUtc,
            toUtc,
            metrics));
    }
}
