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
        var events = await dbContext.UsageEvents
            .AsNoTracking()
            .Where(x => x.TenantId == query.TenantId)
            .ToListAsync(cancellationToken);

        var metrics = events
            .Where(x => x.OccurredAt >= query.From && x.OccurredAt < query.To)
            .GroupBy(x => x.MetricCode, StringComparer.Ordinal)
            .Select(g => new UsageMetricTotals(
                g.Key,
                g.Sum(x => x.Quantity),
                g.Count()))
            .OrderBy(x => x.MetricCode, StringComparer.Ordinal)
            .ToList();

        return Result.Success(new UsageSummaryResponse(
            query.TenantId,
            query.From.ToUniversalTime(),
            query.To.ToUniversalTime(),
            metrics));
    }
}
