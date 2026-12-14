using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using UsageLedger.BuildingBlocks.Http;
using UsageLedger.BuildingBlocks.Slices;

namespace UsageLedger.Modules.Metering.Features.IngestUsageEvent;

internal static class IngestUsageEventEndpoint
{
    public sealed record Request(
        string IdempotencyKey,
        string TenantId,
        string MetricCode,
        long Quantity,
        DateTimeOffset OccurredAt);

    public static void Map(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/metering/events", async (
            Request request,
            ICommandHandler<IngestUsageEventCommand, IngestUsageEventResponse> handler,
            CancellationToken cancellationToken) =>
        {
            var command = new IngestUsageEventCommand(
                request.IdempotencyKey?.Trim() ?? string.Empty,
                request.TenantId?.Trim() ?? string.Empty,
                request.MetricCode?.Trim() ?? string.Empty,
                request.Quantity,
                request.OccurredAt);

            var result = await handler.HandleAsync(command, cancellationToken);
            if (result.IsFailure)
            {
                return ProblemResults.ToProblem(result.Error);
            }

            return result.Value.Deduplicated
                ? Results.Ok(result.Value)
                : Results.Created($"/api/v1/metering/events/{result.Value.EventId}", result.Value);
        })
        .WithName("IngestUsageEvent")
        .WithTags("Metering");
    }
}
