using Microsoft.Extensions.DependencyInjection;

namespace UsageLedger.BuildingBlocks.Slices;

public static class SliceServiceCollectionExtensions
{
    public static IServiceCollection AddCommandSlice<TCommand, TResponse, THandler>(
        this IServiceCollection services)
        where TCommand : ICommand<TResponse>
        where THandler : class, ICommandHandler<TCommand, TResponse>
    {
        services.AddScoped<ICommandHandler<TCommand, TResponse>, THandler>();
        return services;
    }

    public static IServiceCollection AddCommandSlice<TCommand, TResponse, THandler, TValidator>(
        this IServiceCollection services)
        where TCommand : ICommand<TResponse>
        where THandler : class, ICommandHandler<TCommand, TResponse>
        where TValidator : class, IValidator<TCommand>
    {
        services.AddScoped<THandler>();
        services.AddScoped<IValidator<TCommand>, TValidator>();
        services.AddScoped<ICommandHandler<TCommand, TResponse>>(sp =>
            new ValidatingCommandHandlerDecorator<TCommand, TResponse>(
                sp.GetRequiredService<THandler>(),
                sp.GetRequiredService<IValidator<TCommand>>()));
        return services;
    }

    public static IServiceCollection AddQuerySlice<TQuery, TResponse, THandler>(
        this IServiceCollection services)
        where TQuery : IQuery<TResponse>
        where THandler : class, IQueryHandler<TQuery, TResponse>
    {
        services.AddScoped<IQueryHandler<TQuery, TResponse>, THandler>();
        return services;
    }

    public static IServiceCollection AddQuerySlice<TQuery, TResponse, THandler, TValidator>(
        this IServiceCollection services)
        where TQuery : IQuery<TResponse>
        where THandler : class, IQueryHandler<TQuery, TResponse>
        where TValidator : class, IValidator<TQuery>
    {
        services.AddScoped<THandler>();
        services.AddScoped<IValidator<TQuery>, TValidator>();
        services.AddScoped<IQueryHandler<TQuery, TResponse>>(sp =>
            new ValidatingQueryHandlerDecorator<TQuery, TResponse>(
                sp.GetRequiredService<THandler>(),
                sp.GetRequiredService<IValidator<TQuery>>()));
        return services;
    }
}
