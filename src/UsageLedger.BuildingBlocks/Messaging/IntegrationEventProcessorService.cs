using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace UsageLedger.BuildingBlocks.Messaging;

internal sealed class IntegrationEventProcessorService(
    InMemoryIntegrationEventBus bus,
    IIntegrationEventDispatcher dispatcher,
    ILogger<IntegrationEventProcessorService> logger)
    : BackgroundService
{
    private static readonly TimeSpan EventDispatchTimeout = TimeSpan.FromSeconds(10);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Complete the writer on shutdown so buffered events drain before the host exits.
        using var stopRegistration = stoppingToken.Register(bus.Complete);

        await foreach (var integrationEvent in bus.Reader.ReadAllAsync(CancellationToken.None))
        {
            using var timeoutCts = new CancellationTokenSource(EventDispatchTimeout);

            try
            {
                await dispatcher.DispatchAsync(integrationEvent, timeoutCts.Token);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                logger.LogWarning(
                    "Timed out draining integration event {EventType} ({EventId}) during shutdown.",
                    integrationEvent.GetType().Name,
                    integrationEvent.EventId);
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Failed dispatching integration event {EventType} ({EventId}).",
                    integrationEvent.GetType().Name,
                    integrationEvent.EventId);
            }
        }
    }

    public override Task StopAsync(CancellationToken cancellationToken)
    {
        bus.Complete();
        return base.StopAsync(cancellationToken);
    }
}
