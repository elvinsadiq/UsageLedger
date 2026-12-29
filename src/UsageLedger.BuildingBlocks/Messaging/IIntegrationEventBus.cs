namespace UsageLedger.BuildingBlocks.Messaging;

public interface IIntegrationEventBus
{
    ValueTask PublishAsync<TEvent>(TEvent integrationEvent, CancellationToken cancellationToken)
        where TEvent : class, IIntegrationEvent;
}
