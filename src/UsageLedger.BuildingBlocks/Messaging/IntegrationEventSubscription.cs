using Microsoft.Extensions.DependencyInjection;

namespace UsageLedger.BuildingBlocks.Messaging;

internal interface IIntegrationEventSubscription
{
    Type EventType { get; }

    Task DispatchAsync(
        IServiceProvider scopedServices,
        IIntegrationEvent integrationEvent,
        CancellationToken cancellationToken);
}

internal sealed class IntegrationEventSubscription<TEvent, THandler> : IIntegrationEventSubscription
    where TEvent : class, IIntegrationEvent
    where THandler : class, IIntegrationEventHandler<TEvent>
{
    public Type EventType => typeof(TEvent);

    public Task DispatchAsync(
        IServiceProvider scopedServices,
        IIntegrationEvent integrationEvent,
        CancellationToken cancellationToken)
    {
        var handler = scopedServices.GetRequiredService<THandler>();
        return handler.HandleAsync((TEvent)integrationEvent, cancellationToken);
    }
}
