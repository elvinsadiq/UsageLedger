using UsageLedger.BuildingBlocks.Messaging;

namespace UsageLedger.Modules.Invoicing.Contracts;

public sealed record InvoiceFinalizedIntegrationEvent(
    Guid EventId,
    Guid InvoiceId,
    string TenantId,
    string Currency,
    long TotalAmountMinorUnits,
    DateTimeOffset PeriodStartUtc,
    DateTimeOffset PeriodEndUtc,
    DateTimeOffset OccurredAtUtc) : IIntegrationEvent;
