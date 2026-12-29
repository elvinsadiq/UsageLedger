using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using UsageLedger.BuildingBlocks.Http;
using UsageLedger.BuildingBlocks.Slices;

namespace UsageLedger.Modules.Invoicing.Features.GeneratePeriodInvoice;

internal static class GeneratePeriodInvoiceEndpoint
{
    public sealed record Request(
        string TenantId,
        DateTimeOffset PeriodStart,
        DateTimeOffset PeriodEnd);

    public static void Map(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/invoicing/invoices", async (
            Request request,
            ICommandHandler<GeneratePeriodInvoiceCommand, InvoiceResponse> handler,
            CancellationToken cancellationToken) =>
        {
            var command = new GeneratePeriodInvoiceCommand(
                request.TenantId?.Trim() ?? string.Empty,
                request.PeriodStart,
                request.PeriodEnd);

            var result = await handler.HandleAsync(command, cancellationToken);
            return result.IsFailure
                ? ProblemResults.ToProblem(result.Error)
                : Results.Created($"/api/v1/invoicing/invoices/{result.Value.InvoiceId}", result.Value);
        })
        .WithName("GeneratePeriodInvoice")
        .WithTags("Invoicing");
    }
}
