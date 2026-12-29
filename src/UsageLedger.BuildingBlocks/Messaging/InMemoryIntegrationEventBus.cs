using System.Threading.Channels;
using Microsoft.Extensions.Options;

namespace UsageLedger.BuildingBlocks.Messaging;

internal sealed class InMemoryIntegrationEventBus : IIntegrationEventBus
{
    private readonly Channel<IIntegrationEvent> _channel;

    public InMemoryIntegrationEventBus(IOptions<DispatcherOptions> options)
    {
        var channelOptions = new BoundedChannelOptions(options.Value.ChannelCapacity)
        {
            FullMode = BoundedChannelFullMode.Wait,
            SingleReader = true,
            SingleWriter = false
        };

        _channel = Channel.CreateBounded<IIntegrationEvent>(channelOptions);
    }

    internal ChannelReader<IIntegrationEvent> Reader => _channel.Reader;

    public ValueTask PublishAsync<TEvent>(TEvent integrationEvent, CancellationToken cancellationToken)
        where TEvent : class, IIntegrationEvent
    {
        return _channel.Writer.WriteAsync(integrationEvent, cancellationToken);
    }

    internal void Complete() => _channel.Writer.TryComplete();
}
