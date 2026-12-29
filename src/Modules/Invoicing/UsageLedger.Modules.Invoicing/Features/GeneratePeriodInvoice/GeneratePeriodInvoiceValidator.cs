using UsageLedger.BuildingBlocks.Results;
using UsageLedger.BuildingBlocks.Slices;

namespace UsageLedger.Modules.Invoicing.Features.GeneratePeriodInvoice;

internal sealed class GeneratePeriodInvoiceValidator : IValidator<GeneratePeriodInvoiceCommand>
{
    private static readonly TimeSpan MaxPeriod = TimeSpan.FromDays(366);

    public Error? Validate(GeneratePeriodInvoiceCommand request)
    {
        if (string.IsNullOrWhiteSpace(request.TenantId) || request.TenantId.Length > 64)
        {
            return Error.Validation(
                "invoicing.invalid_tenant_id",
                "TenantId must be between 1 and 64 characters.");
        }

        if (request.PeriodStart == default || request.PeriodEnd == default)
        {
            return Error.Validation(
                "invoicing.invalid_period",
                "Both PeriodStart and PeriodEnd are required.");
        }

        var startUtc = request.PeriodStart.ToUniversalTime();
        var endUtc = request.PeriodEnd.ToUniversalTime();

        if (startUtc >= endUtc)
        {
            return Error.Validation(
                "invoicing.invalid_period",
                "PeriodStart must be strictly earlier than PeriodEnd.");
        }

        if (endUtc - startUtc > MaxPeriod)
        {
            return Error.Validation(
                "invoicing.period_too_large",
                "Invoice billing period cannot exceed 366 days.");
        }

        return null;
    }
}
