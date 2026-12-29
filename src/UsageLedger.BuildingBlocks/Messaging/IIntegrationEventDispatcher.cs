namespace UsageLedger.BuildingBlocks.Messaging;

public interface IIntegrationEventDispatcher
{
    Task DispatchAsync(IIntegrationEvent integrationEvent, CancellationToken cancellationToken);
}
