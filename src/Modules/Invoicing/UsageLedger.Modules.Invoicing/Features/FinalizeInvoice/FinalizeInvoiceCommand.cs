using UsageLedger.BuildingBlocks.Slices;

namespace UsageLedger.Modules.Invoicing.Features.FinalizeInvoice;

public sealed record FinalizeInvoiceCommand(Guid InvoiceId) : ICommand<InvoiceResponse>;
