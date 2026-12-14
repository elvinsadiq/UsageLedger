using UsageLedger.BuildingBlocks.Results;

namespace UsageLedger.BuildingBlocks.Slices;

public interface ICommandHandler<in TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
    Task<Result<TResponse>> HandleAsync(TCommand command, CancellationToken cancellationToken);
}
