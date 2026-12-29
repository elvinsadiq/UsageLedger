using Microsoft.EntityFrameworkCore;
using UsageLedger.BuildingBlocks.Messaging;
using UsageLedger.BuildingBlocks.Results;
using UsageLedger.BuildingBlocks.Slices;
using UsageLedger.Modules.Invoicing.Contracts;
using UsageLedger.Modules.Invoicing.Persistence;

namespace UsageLedger.Modules.Invoicing.Features.FinalizeInvoice;

internal sealed class FinalizeInvoiceHandler(
    InvoicingDbContext dbContext,
    IIntegrationEventBus eventBus)
    : ICommandHandler<FinalizeInvoiceCommand, InvoiceResponse>
{
    public async Task<Result<InvoiceResponse>> HandleAsync(
        FinalizeInvoiceCommand command,
        CancellationToken cancellationToken)
    {
        var invoice = await dbContext.Invoices
            .Include(x => x.Lines)
            .FirstOrDefaultAsync(x => x.Id == command.InvoiceId, cancellationToken);

        if (invoice is null)
        {
            return Result.Failure<InvoiceResponse>(
                Error.NotFound(
                    "invoicing.invoice_not_found",
                    $"Invoice '{command.InvoiceId}' was not found."));
        }

        if (invoice.Status == InvoiceStatus.Void)
        {
            return Result.Failure<InvoiceResponse>(
                Error.Conflict(
                    "invoicing.invoice_void",
                    $"Invoice '{command.InvoiceId}' is void and cannot be finalized."));
        }

        if (invoice.Status == InvoiceStatus.Finalized)
        {
            return Result.Success(invoice.ToResponse());
        }

        var finalizedAtUtc = DateTimeOffset.UtcNow;
        invoice.Status = InvoiceStatus.Finalized;
        invoice.FinalizedAtUtc = finalizedAtUtc;

        await dbContext.SaveChangesAsync(cancellationToken);

        await eventBus.PublishAsync(
            new InvoiceFinalizedIntegrationEvent(
                Guid.NewGuid(),
                invoice.Id,
                invoice.TenantId,
                invoice.Currency,
                invoice.TotalAmountMinorUnits,
                invoice.PeriodStartUtc,
                invoice.PeriodEndUtc,
                finalizedAtUtc),
            cancellationToken);

        return Result.Success(invoice.ToResponse());
    }
}
