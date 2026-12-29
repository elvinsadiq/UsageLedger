using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using UsageLedger.BuildingBlocks.Results;
using UsageLedger.BuildingBlocks.Slices;
using UsageLedger.Modules.Invoicing.Persistence;
using UsageLedger.Modules.Metering.Contracts;

namespace UsageLedger.Modules.Invoicing.Features.GeneratePeriodInvoice;

internal sealed class GeneratePeriodInvoiceHandler(
    InvoicingDbContext dbContext,
    IMeteringWindowReader meteringReader)
    : ICommandHandler<GeneratePeriodInvoiceCommand, InvoiceResponse>
{
    public async Task<Result<InvoiceResponse>> HandleAsync(
        GeneratePeriodInvoiceCommand command,
        CancellationToken cancellationToken)
    {
        var startUtc = command.PeriodStart.ToUniversalTime();
        var endUtc = command.PeriodEnd.ToUniversalTime();
        var startTicks = startUtc.UtcTicks;
        var endTicks = endUtc.UtcTicks;

        var duplicateExists = await dbContext.Invoices
            .AsNoTracking()
            .AnyAsync(
                x => x.TenantId == command.TenantId
                    && x.PeriodStartUtcTicks == startTicks
                    && x.PeriodEndUtcTicks == endTicks
                    && x.Status != InvoiceStatus.Void,
                cancellationToken);

        if (duplicateExists)
        {
            return Result.Failure<InvoiceResponse>(DuplicatePeriodError(command.TenantId, startUtc, endUtc));
        }

        var summary = await meteringReader.ReadWindowAsync(
            command.TenantId,
            startUtc,
            endUtc,
            cancellationToken);

        if (summary.Metrics.Count == 0)
        {
            return Result.Failure<InvoiceResponse>(
                Error.Validation(
                    "invoicing.no_billable_usage",
                    "No billable usage found in the specified window."));
        }

        var metricCodes = summary.Metrics
            .Select(static m => m.MetricCode)
            .Distinct(StringComparer.Ordinal)
            .ToList();

        var tariffs = await dbContext.Tariffs
            .AsNoTracking()
            .Where(t => metricCodes.Contains(t.MetricCode))
            .ToDictionaryAsync(t => t.MetricCode, StringComparer.Ordinal, cancellationToken);

        foreach (var metric in summary.Metrics)
        {
            if (!tariffs.ContainsKey(metric.MetricCode))
            {
                return Result.Failure<InvoiceResponse>(
                    Error.Validation(
                        "invoicing.missing_tariff",
                        $"Missing tariff for metric '{metric.MetricCode}'."));
            }
        }

        var currencies = tariffs.Values
            .Select(static t => t.Currency)
            .Distinct(StringComparer.Ordinal)
            .ToList();

        if (currencies.Count != 1)
        {
            return Result.Failure<InvoiceResponse>(
                Error.Validation(
                    "invoicing.mixed_currencies",
                    "All metrics in an invoice period must share one tariff currency."));
        }

        var invoiceId = Guid.NewGuid();
        var lines = new List<InvoiceLineRecord>(summary.Metrics.Count);
        long totalAmount = 0;

        try
        {
            foreach (var metric in summary.Metrics)
            {
                var tariff = tariffs[metric.MetricCode];
                var billableBlocks = (metric.TotalQuantity - 1) / tariff.UnitSize + 1;
                var lineAmount = checked(billableBlocks * tariff.UnitPriceMinorUnits);
                totalAmount = checked(totalAmount + lineAmount);

                lines.Add(new InvoiceLineRecord
                {
                    Id = Guid.NewGuid(),
                    InvoiceId = invoiceId,
                    MetricCode = metric.MetricCode,
                    TotalQuantity = metric.TotalQuantity,
                    UnitSize = tariff.UnitSize,
                    UnitPriceMinorUnits = tariff.UnitPriceMinorUnits,
                    LineAmountMinorUnits = lineAmount
                });
            }
        }
        catch (OverflowException)
        {
            return Result.Failure<InvoiceResponse>(
                Error.Validation(
                    "invoicing.amount_overflow",
                    "Calculated invoice total exceeds supported minor-unit bounds."));
        }

        var invoice = new InvoiceRecord
        {
            Id = invoiceId,
            TenantId = command.TenantId,
            PeriodStartUtc = startUtc,
            PeriodEndUtc = endUtc,
            PeriodStartUtcTicks = startTicks,
            PeriodEndUtcTicks = endTicks,
            Currency = currencies[0],
            Status = InvoiceStatus.Draft,
            TotalAmountMinorUnits = totalAmount,
            CreatedAtUtc = DateTimeOffset.UtcNow
        };
        invoice.Lines.AddRange(lines);

        dbContext.Invoices.Add(invoice);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqliteException { SqliteErrorCode: 19 })
        {
            // Concurrent request inserted an active invoice for the same billing window.
            dbContext.ChangeTracker.Clear();
            return Result.Failure<InvoiceResponse>(DuplicatePeriodError(command.TenantId, startUtc, endUtc));
        }

        return Result.Success(invoice.ToResponse());
    }

    private static Error DuplicatePeriodError(string tenantId, DateTimeOffset startUtc, DateTimeOffset endUtc) =>
        Error.Conflict(
            "invoicing.duplicate_period",
            $"An active invoice already exists for tenant '{tenantId}' covering {startUtc:O} to {endUtc:O}.");
}
