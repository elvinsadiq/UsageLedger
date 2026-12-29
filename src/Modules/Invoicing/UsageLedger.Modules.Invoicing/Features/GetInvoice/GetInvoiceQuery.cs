using UsageLedger.BuildingBlocks.Slices;

namespace UsageLedger.Modules.Invoicing.Features.GetInvoice;

public sealed record GetInvoiceQuery(Guid InvoiceId) : IQuery<InvoiceResponse>;
