namespace UsageLedger.BuildingBlocks.Messaging;

public sealed class DispatcherOptions
{
    public const string SectionName = "UsageLedger:Dispatcher";

    public int ChannelCapacity { get; init; } = 1024;
}
