using Microsoft.EntityFrameworkCore;
using UsageLedger.BuildingBlocks.Results;
using UsageLedger.BuildingBlocks.Slices;
using UsageLedger.Modules.Invoicing.Persistence;

namespace UsageLedger.Modules.Invoicing.Features.UpsertTariff;

internal sealed class UpsertTariffHandler(InvoicingDbContext dbContext)
    : ICommandHandler<UpsertTariffCommand, TariffResponse>
{
    public async Task<Result<TariffResponse>> HandleAsync(
        UpsertTariffCommand command,
        CancellationToken cancellationToken)
    {
        var normalizedCurrency = command.Currency.ToUpperInvariant();
        var nowUtc = DateTimeOffset.UtcNow;

        var existing = await dbContext.Tariffs
            .FirstOrDefaultAsync(x => x.MetricCode == command.MetricCode, cancellationToken);

        if (existing is null)
        {
            existing = new TariffRecord
            {
                Id = Guid.NewGuid(),
                MetricCode = command.MetricCode,
                UnitPriceMinorUnits = command.UnitPriceMinorUnits,
                UnitSize = command.UnitSize,
                Currency = normalizedCurrency,
                UpdatedAtUtc = nowUtc
            };

            dbContext.Tariffs.Add(existing);
        }
        else
        {
            existing.UnitPriceMinorUnits = command.UnitPriceMinorUnits;
            existing.UnitSize = command.UnitSize;
            existing.Currency = normalizedCurrency;
            existing.UpdatedAtUtc = nowUtc;
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(new TariffResponse(
            existing.Id,
            existing.MetricCode,
            existing.UnitPriceMinorUnits,
            existing.UnitSize,
            existing.Currency,
            existing.UpdatedAtUtc));
    }
}
