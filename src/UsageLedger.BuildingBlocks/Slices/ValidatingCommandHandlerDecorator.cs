using UsageLedger.BuildingBlocks.Results;

namespace UsageLedger.BuildingBlocks.Slices;

public sealed class ValidatingCommandHandlerDecorator<TCommand, TResponse>(
    ICommandHandler<TCommand, TResponse> inner,
    IValidator<TCommand> validator)
    : ICommandHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
    public Task<Result<TResponse>> HandleAsync(TCommand command, CancellationToken cancellationToken)
    {
        var error = validator.Validate(command);
        return error is not null
            ? Task.FromResult(Result.Failure<TResponse>(error))
            : inner.HandleAsync(command, cancellationToken);
    }
}
