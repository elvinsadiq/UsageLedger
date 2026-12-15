using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using UsageLedger.BuildingBlocks.Results;
using UsageLedger.BuildingBlocks.Slices;
using UsageLedger.Modules.Metering.Persistence;

namespace UsageLedger.Modules.Metering.Features.IngestUsageEvent;

internal sealed class IngestUsageEventHandler(MeteringDbContext dbContext)
    : ICommandHandler<IngestUsageEventCommand, IngestUsageEventResponse>
{
    public async Task<Result<IngestUsageEventResponse>> HandleAsync(
        IngestUsageEventCommand command,
        CancellationToken cancellationToken)
    {
        var existing = await dbContext.UsageEvents
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.IdempotencyKey == command.IdempotencyKey, cancellationToken);

        if (existing is not null)
        {
            return Result.Success(new IngestUsageEventResponse(
                existing.Id,
                existing.IdempotencyKey,
                Deduplicated: true,
                existing.RecordedAtUtc));
        }

        var occurredAtUtc = command.OccurredAt.ToUniversalTime();

        var record = new UsageEventRecord
        {
            Id = Guid.NewGuid(),
            IdempotencyKey = command.IdempotencyKey,
            TenantId = command.TenantId,
            MetricCode = command.MetricCode,
            Quantity = command.Quantity,
            OccurredAt = occurredAtUtc,
            OccurredAtUtcTicks = occurredAtUtc.UtcTicks,
            RecordedAtUtc = DateTimeOffset.UtcNow
        };

        dbContext.UsageEvents.Add(record);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(new IngestUsageEventResponse(
                record.Id,
                record.IdempotencyKey,
                Deduplicated: false,
                record.RecordedAtUtc));
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqliteException { SqliteErrorCode: 19 })
        {
            // Concurrent duplicate write lost the unique-index race; return the persisted winner.
            dbContext.ChangeTracker.Clear();

            var winner = await dbContext.UsageEvents
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.IdempotencyKey == command.IdempotencyKey, cancellationToken);

            if (winner is null)
            {
                return Result.Failure<IngestUsageEventResponse>(
                    Error.Conflict("metering.idempotency_conflict", "Concurrent usage event write conflicted."));
            }

            return Result.Success(new IngestUsageEventResponse(
                winner.Id,
                winner.IdempotencyKey,
                Deduplicated: true,
                winner.RecordedAtUtc));
        }
    }
}
