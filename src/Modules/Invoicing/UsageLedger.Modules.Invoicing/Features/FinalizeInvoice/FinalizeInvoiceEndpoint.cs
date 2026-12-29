using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using UsageLedger.BuildingBlocks.Http;
using UsageLedger.BuildingBlocks.Slices;

namespace UsageLedger.Modules.Invoicing.Features.FinalizeInvoice;

internal static class FinalizeInvoiceEndpoint
{
    public static void Map(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/invoicing/invoices/{invoiceId:guid}/finalize", async (
            Guid invoiceId,
            ICommandHandler<FinalizeInvoiceCommand, InvoiceResponse> handler,
            CancellationToken cancellationToken) =>
        {
            var result = await handler.HandleAsync(new FinalizeInvoiceCommand(invoiceId), cancellationToken);
            return result.IsFailure
                ? ProblemResults.ToProblem(result.Error)
                : Results.Ok(result.Value);
        })
        .WithName("FinalizeInvoice")
        .WithTags("Invoicing");
    }
}
