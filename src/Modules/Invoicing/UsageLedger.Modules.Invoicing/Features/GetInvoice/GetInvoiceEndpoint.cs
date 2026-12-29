using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using UsageLedger.BuildingBlocks.Http;
using UsageLedger.BuildingBlocks.Slices;

namespace UsageLedger.Modules.Invoicing.Features.GetInvoice;

internal static class GetInvoiceEndpoint
{
    public static void Map(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/invoicing/invoices/{invoiceId:guid}", async (
            Guid invoiceId,
            IQueryHandler<GetInvoiceQuery, InvoiceResponse> handler,
            CancellationToken cancellationToken) =>
        {
            var result = await handler.HandleAsync(new GetInvoiceQuery(invoiceId), cancellationToken);
            return result.IsFailure
                ? ProblemResults.ToProblem(result.Error)
                : Results.Ok(result.Value);
        })
        .WithName("GetInvoice")
        .WithTags("Invoicing");
    }
}
