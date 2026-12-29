using Microsoft.Extensions.DependencyInjection;

namespace UsageLedger.BuildingBlocks.Messaging;

public static class MessagingServiceCollectionExtensions
{
    public static IServiceCollection AddIntegrationMessaging(this IServiceCollection services)
    {
        services.AddSingleton<InMemoryIntegrationEventBus>();
        services.AddSingleton<IIntegrationEventBus>(sp => sp.GetRequiredService<InMemoryIntegrationEventBus>());
        services.AddSingleton<IIntegrationEventDispatcher, IntegrationEventDispatcher>();
        services.AddHostedService<IntegrationEventProcessorService>();
        return services;
    }

    public static IServiceCollection AddIntegrationEventHandler<TEvent, THandler>(
        this IServiceCollection services)
        where TEvent : class, IIntegrationEvent
        where THandler : class, IIntegrationEventHandler<TEvent>
    {
        services.AddScoped<THandler>();
        services.AddSingleton<IIntegrationEventSubscription, IntegrationEventSubscription<TEvent, THandler>>();
        return services;
    }
}
