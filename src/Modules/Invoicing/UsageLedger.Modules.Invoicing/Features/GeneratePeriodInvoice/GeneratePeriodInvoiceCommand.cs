using UsageLedger.BuildingBlocks.Slices;

namespace UsageLedger.Modules.Invoicing.Features.GeneratePeriodInvoice;

public sealed record GeneratePeriodInvoiceCommand(
    string TenantId,
    DateTimeOffset PeriodStart,
    DateTimeOffset PeriodEnd) : ICommand<InvoiceResponse>;
