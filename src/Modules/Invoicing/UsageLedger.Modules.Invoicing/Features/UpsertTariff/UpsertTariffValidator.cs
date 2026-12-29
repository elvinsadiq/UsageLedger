using UsageLedger.BuildingBlocks.Results;
using UsageLedger.BuildingBlocks.Slices;

namespace UsageLedger.Modules.Invoicing.Features.UpsertTariff;

internal sealed class UpsertTariffValidator : IValidator<UpsertTariffCommand>
{
    public Error? Validate(UpsertTariffCommand request)
    {
        if (string.IsNullOrWhiteSpace(request.MetricCode) || request.MetricCode.Length > 64)
        {
            return Error.Validation(
                "invoicing.invalid_metric_code",
                "MetricCode must be between 1 and 64 characters.");
        }

        if (request.UnitPriceMinorUnits < 0)
        {
            return Error.Validation(
                "invoicing.invalid_unit_price",
                "UnitPriceMinorUnits cannot be negative.");
        }

        if (request.UnitSize <= 0)
        {
            return Error.Validation(
                "invoicing.invalid_unit_size",
                "UnitSize must be greater than zero.");
        }

        if (string.IsNullOrWhiteSpace(request.Currency) ||
            request.Currency.Length != 3 ||
            !request.Currency.All(char.IsAsciiLetter))
        {
            return Error.Validation(
                "invoicing.invalid_currency",
                "Currency must be a 3-letter ISO code.");
        }

        return null;
    }
}
