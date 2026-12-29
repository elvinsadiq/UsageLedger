using UsageLedger.BuildingBlocks.Slices;

namespace UsageLedger.Modules.Invoicing.Features.UpsertTariff;

public sealed record UpsertTariffCommand(
    string MetricCode,
    long UnitPriceMinorUnits,
    long UnitSize,
    string Currency) : ICommand<TariffResponse>;

public sealed record TariffResponse(
    Guid TariffId,
    string MetricCode,
    long UnitPriceMinorUnits,
    long UnitSize,
    string Currency,
    DateTimeOffset UpdatedAtUtc);
