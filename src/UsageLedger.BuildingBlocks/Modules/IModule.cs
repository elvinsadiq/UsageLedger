using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace UsageLedger.BuildingBlocks.Modules;

public interface IModule
{
    string Name { get; }

    void RegisterServices(IServiceCollection services, IConfiguration configuration);

    Task InitializeAsync(IServiceProvider services, CancellationToken cancellationToken);

    void MapEndpoints(IEndpointRouteBuilder endpoints);
}
