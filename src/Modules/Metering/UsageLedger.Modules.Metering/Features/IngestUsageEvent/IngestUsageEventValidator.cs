using UsageLedger.BuildingBlocks.Results;
using UsageLedger.BuildingBlocks.Slices;

namespace UsageLedger.Modules.Metering.Features.IngestUsageEvent;

internal sealed class IngestUsageEventValidator : IValidator<IngestUsageEventCommand>
{
    public Error? Validate(IngestUsageEventCommand request)
    {
        if (string.IsNullOrWhiteSpace(request.IdempotencyKey) || request.IdempotencyKey.Length > 128)
        {
            return Error.Validation(
                "metering.invalid_idempotency_key",
                "IdempotencyKey must be between 1 and 128 characters.");
        }

        if (string.IsNullOrWhiteSpace(request.TenantId) || request.TenantId.Length > 64)
        {
            return Error.Validation(
                "metering.invalid_tenant_id",
                "TenantId must be between 1 and 64 characters.");
        }

        if (string.IsNullOrWhiteSpace(request.MetricCode) || request.MetricCode.Length > 64)
        {
            return Error.Validation(
                "metering.invalid_metric_code",
                "MetricCode must be between 1 and 64 characters.");
        }

        if (request.Quantity <= 0)
        {
            return Error.Validation(
                "metering.invalid_quantity",
                "Quantity must be greater than zero.");
        }

        if (request.OccurredAt == default)
        {
            return Error.Validation(
                "metering.invalid_occurred_at",
                "OccurredAt must be a valid timestamp.");
        }

        return null;
    }
}
