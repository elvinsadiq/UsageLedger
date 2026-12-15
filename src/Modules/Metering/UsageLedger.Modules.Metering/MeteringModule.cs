using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using UsageLedger.BuildingBlocks.Modules;
using UsageLedger.BuildingBlocks.Slices;
using UsageLedger.BuildingBlocks.Storage;
using UsageLedger.Modules.Metering.Contracts;
using UsageLedger.Modules.Metering.Features.GetUsageSummary;
using UsageLedger.Modules.Metering.Features.IngestUsageEvent;
using UsageLedger.Modules.Metering.Features.ReadBillableWindow;
using UsageLedger.Modules.Metering.Persistence;

namespace UsageLedger.Modules.Metering;

public sealed class MeteringModule : IModule
{
    public string Name => "Metering";

    public void RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton(sp =>
            new SqliteBusyTimeoutInterceptor(
                sp.GetRequiredService<IOptions<StorageOptions>>().Value.BusyTimeoutSeconds));

        services.AddDbContext<MeteringDbContext>((sp, options) =>
        {
            var storage = sp.GetRequiredService<IOptions<StorageOptions>>().Value;
            options.UseSqlite(storage.BuildModuleConnectionString("metering"));
            options.AddInterceptors(sp.GetRequiredService<SqliteBusyTimeoutInterceptor>());
        });

        services.AddCommandSlice<
            IngestUsageEventCommand,
            IngestUsageEventResponse,
            IngestUsageEventHandler,
            IngestUsageEventValidator>();

        services.AddQuerySlice<
            GetUsageSummaryQuery,
            UsageSummaryResponse,
            GetUsageSummaryHandler,
            GetUsageSummaryValidator>();

        services.AddScoped<IMeteringWindowReader, MeteringWindowReader>();
    }

    public async Task InitializeAsync(IServiceProvider services, CancellationToken cancellationToken)
    {
        await using var scope = services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<MeteringDbContext>();
        await dbContext.Database.EnsureCreatedAsync(cancellationToken);
        await dbContext.Database.ExecuteSqlRawAsync(
            "PRAGMA journal_mode=WAL; PRAGMA synchronous=NORMAL;",
            cancellationToken);
    }

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        IngestUsageEventEndpoint.Map(endpoints);
        GetUsageSummaryEndpoint.Map(endpoints);
    }
}
