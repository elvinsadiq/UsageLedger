using Microsoft.EntityFrameworkCore;
using UsageLedger.BuildingBlocks.Results;
using UsageLedger.BuildingBlocks.Slices;
using UsageLedger.Modules.Invoicing.Persistence;

namespace UsageLedger.Modules.Invoicing.Features.GetInvoice;

internal sealed class GetInvoiceHandler(InvoicingDbContext dbContext)
    : IQueryHandler<GetInvoiceQuery, InvoiceResponse>
{
    public async Task<Result<InvoiceResponse>> HandleAsync(
        GetInvoiceQuery query,
        CancellationToken cancellationToken)
    {
        var invoice = await dbContext.Invoices
            .AsNoTracking()
            .Include(x => x.Lines)
            .FirstOrDefaultAsync(x => x.Id == query.InvoiceId, cancellationToken);

        return invoice is null
            ? Result.Failure<InvoiceResponse>(
                Error.NotFound(
                    "invoicing.invoice_not_found",
                    $"Invoice '{query.InvoiceId}' was not found."))
            : Result.Success(invoice.ToResponse());
    }
}
