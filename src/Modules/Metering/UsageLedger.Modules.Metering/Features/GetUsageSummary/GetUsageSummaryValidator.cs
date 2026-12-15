using UsageLedger.BuildingBlocks.Results;
using UsageLedger.BuildingBlocks.Slices;

namespace UsageLedger.Modules.Metering.Features.GetUsageSummary;

internal sealed class GetUsageSummaryValidator : IValidator<GetUsageSummaryQuery>
{
    private static readonly TimeSpan MaxWindow = TimeSpan.FromDays(366);

    public Error? Validate(GetUsageSummaryQuery request)
    {
        if (string.IsNullOrWhiteSpace(request.TenantId) || request.TenantId.Length > 64)
        {
            return Error.Validation(
                "metering.invalid_tenant_id",
                "TenantId must be between 1 and 64 characters.");
        }

        if (request.From == default || request.To == default)
        {
            return Error.Validation(
                "metering.invalid_window",
                "Both 'from' and 'to' window timestamps are required.");
        }

        var fromUtc = request.From.ToUniversalTime();
        var toUtc = request.To.ToUniversalTime();

        if (fromUtc >= toUtc)
        {
            return Error.Validation(
                "metering.invalid_window",
                "Window 'from' timestamp must be strictly earlier than 'to'.");
        }

        if (toUtc - fromUtc > MaxWindow)
        {
            return Error.Validation(
                "metering.window_too_large",
                "Query window cannot exceed 366 days.");
        }

        return null;
    }
}
