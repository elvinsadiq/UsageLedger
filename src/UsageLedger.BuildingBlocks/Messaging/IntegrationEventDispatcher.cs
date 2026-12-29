using System.Collections.Frozen;
using Microsoft.Extensions.DependencyInjection;

namespace UsageLedger.BuildingBlocks.Messaging;

internal sealed class IntegrationEventDispatcher(
    IServiceScopeFactory scopeFactory,
    IEnumerable<IIntegrationEventSubscription> subscriptions)
    : IIntegrationEventDispatcher
{
    private readonly FrozenDictionary<Type, IIntegrationEventSubscription[]> _subscriptions =
        subscriptions
            .GroupBy(static s => s.EventType)
            .ToFrozenDictionary(static g => g.Key, static g => g.ToArray());

    public async Task DispatchAsync(IIntegrationEvent integrationEvent, CancellationToken cancellationToken)
    {
        if (!_subscriptions.TryGetValue(integrationEvent.GetType(), out var handlers) || handlers.Length == 0)
        {
            return;
        }

        await using var scope = scopeFactory.CreateAsyncScope();
        foreach (var subscription in handlers)
        {
            await subscription.DispatchAsync(scope.ServiceProvider, integrationEvent, cancellationToken);
        }
    }
}
