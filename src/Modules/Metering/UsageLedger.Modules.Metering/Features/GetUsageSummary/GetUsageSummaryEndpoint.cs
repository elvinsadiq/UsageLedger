using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using UsageLedger.BuildingBlocks.Http;
using UsageLedger.BuildingBlocks.Slices;

namespace UsageLedger.Modules.Metering.Features.GetUsageSummary;

internal static class GetUsageSummaryEndpoint
{
    public static void Map(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/metering/tenants/{tenantId}/summary", async (
            string tenantId,
            [FromQuery] DateTimeOffset from,
            [FromQuery] DateTimeOffset to,
            IQueryHandler<GetUsageSummaryQuery, UsageSummaryResponse> handler,
            CancellationToken cancellationToken) =>
        {
            var result = await handler.HandleAsync(
                new GetUsageSummaryQuery(tenantId.Trim(), from, to),
                cancellationToken);

            return result.IsFailure
                ? ProblemResults.ToProblem(result.Error)
                : Results.Ok(result.Value);
        })
        .WithName("GetUsageSummary")
        .WithTags("Metering");
    }
}
