using UsageLedger.BuildingBlocks.Results;

namespace UsageLedger.BuildingBlocks.Slices;

public sealed class ValidatingQueryHandlerDecorator<TQuery, TResponse>(
    IQueryHandler<TQuery, TResponse> inner,
    IValidator<TQuery> validator)
    : IQueryHandler<TQuery, TResponse>
    where TQuery : IQuery<TResponse>
{
    public Task<Result<TResponse>> HandleAsync(TQuery query, CancellationToken cancellationToken)
    {
        var error = validator.Validate(query);
        return error is not null
            ? Task.FromResult(Result.Failure<TResponse>(error))
            : inner.HandleAsync(query, cancellationToken);
    }
}
