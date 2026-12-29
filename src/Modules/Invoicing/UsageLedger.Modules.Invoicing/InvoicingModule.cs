using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using UsageLedger.BuildingBlocks.Modules;
using UsageLedger.BuildingBlocks.Slices;
using UsageLedger.BuildingBlocks.Storage;
using UsageLedger.Modules.Invoicing.Features;
using UsageLedger.Modules.Invoicing.Features.FinalizeInvoice;
using UsageLedger.Modules.Invoicing.Features.GeneratePeriodInvoice;
using UsageLedger.Modules.Invoicing.Features.GetInvoice;
using UsageLedger.Modules.Invoicing.Features.UpsertTariff;
using UsageLedger.Modules.Invoicing.Persistence;

namespace UsageLedger.Modules.Invoicing;

public sealed class InvoicingModule : IModule
{
    public string Name => "Invoicing";

    public void RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton(sp =>
            new SqliteBusyTimeoutInterceptor(
                sp.GetRequiredService<IOptions<StorageOptions>>().Value.BusyTimeoutSeconds));

        services.AddDbContext<InvoicingDbContext>((sp, options) =>
        {
            var storage = sp.GetRequiredService<IOptions<StorageOptions>>().Value;
            options.UseSqlite(storage.BuildModuleConnectionString("invoicing"));
            options.AddInterceptors(sp.GetRequiredService<SqliteBusyTimeoutInterceptor>());
        });

        services.AddCommandSlice<
            UpsertTariffCommand,
            TariffResponse,
            UpsertTariffHandler,
            UpsertTariffValidator>();

        services.AddCommandSlice<
            GeneratePeriodInvoiceCommand,
            InvoiceResponse,
            GeneratePeriodInvoiceHandler,
            GeneratePeriodInvoiceValidator>();

        services.AddCommandSlice<
            FinalizeInvoiceCommand,
            InvoiceResponse,
            FinalizeInvoiceHandler>();

        services.AddQuerySlice<
            GetInvoiceQuery,
            InvoiceResponse,
            GetInvoiceHandler>();
    }

    public async Task InitializeAsync(IServiceProvider services, CancellationToken cancellationToken)
    {
        await using var scope = services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<InvoicingDbContext>();
        await dbContext.Database.EnsureCreatedAsync(cancellationToken);
        await dbContext.Database.ExecuteSqlRawAsync(
            "PRAGMA journal_mode=WAL; PRAGMA synchronous=NORMAL;",
            cancellationToken);
    }

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        UpsertTariffEndpoint.Map(endpoints);
        GeneratePeriodInvoiceEndpoint.Map(endpoints);
        FinalizeInvoiceEndpoint.Map(endpoints);
        GetInvoiceEndpoint.Map(endpoints);
    }
}
