using UsageLedger.Modules.Invoicing.Persistence;

namespace UsageLedger.Modules.Invoicing.Features;

public sealed record InvoiceLineDto(
    string MetricCode,
    long TotalQuantity,
    long UnitSize,
    long UnitPriceMinorUnits,
    long LineAmountMinorUnits);

public sealed record InvoiceResponse(
    Guid InvoiceId,
    string TenantId,
    DateTimeOffset PeriodStartUtc,
    DateTimeOffset PeriodEndUtc,
    string Currency,
    string Status,
    long TotalAmountMinorUnits,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset? FinalizedAtUtc,
    IReadOnlyList<InvoiceLineDto> Lines);

internal static class InvoiceMappings
{
    public static InvoiceResponse ToResponse(this InvoiceRecord invoice)
    {
        var lines = invoice.Lines
            .OrderBy(static line => line.MetricCode, StringComparer.Ordinal)
            .Select(static line => new InvoiceLineDto(
                line.MetricCode,
                line.TotalQuantity,
                line.UnitSize,
                line.UnitPriceMinorUnits,
                line.LineAmountMinorUnits))
            .ToList();

        return new InvoiceResponse(
            invoice.Id,
            invoice.TenantId,
            invoice.PeriodStartUtc,
            invoice.PeriodEndUtc,
            invoice.Currency,
            invoice.Status.ToString(),
            invoice.TotalAmountMinorUnits,
            invoice.CreatedAtUtc,
            invoice.FinalizedAtUtc,
            lines);
    }
}
