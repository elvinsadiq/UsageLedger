using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using UsageLedger.BuildingBlocks.Http;
using UsageLedger.BuildingBlocks.Slices;

namespace UsageLedger.Modules.Invoicing.Features.UpsertTariff;

internal static class UpsertTariffEndpoint
{
    public sealed record Request(
        long UnitPriceMinorUnits,
        long UnitSize,
        string Currency);

    public static void Map(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPut("/invoicing/tariffs/{metricCode}", async (
            string metricCode,
            Request request,
            ICommandHandler<UpsertTariffCommand, TariffResponse> handler,
            CancellationToken cancellationToken) =>
        {
            var command = new UpsertTariffCommand(
                metricCode.Trim(),
                request.UnitPriceMinorUnits,
                request.UnitSize,
                request.Currency?.Trim() ?? string.Empty);

            var result = await handler.HandleAsync(command, cancellationToken);
            return result.IsFailure
                ? ProblemResults.ToProblem(result.Error)
                : Results.Ok(result.Value);
        })
        .WithName("UpsertTariff")
        .WithTags("Invoicing");
    }
}
