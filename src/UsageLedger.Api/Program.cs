using UsageLedger.BuildingBlocks.Messaging;
using UsageLedger.BuildingBlocks.Modules;
using UsageLedger.BuildingBlocks.Storage;
using UsageLedger.Modules.Invoicing;
using UsageLedger.Modules.Metering;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();
builder.Services.AddIntegrationMessaging();

builder.Services
    .AddOptions<StorageOptions>()
    .BindConfiguration(StorageOptions.SectionName)
    .Validate(
        options => !string.IsNullOrWhiteSpace(options.DataDirectory) && options.BusyTimeoutSeconds is >= 1 and <= 60,
        "StorageOptions require a non-empty DataDirectory and BusyTimeoutSeconds between 1 and 60.")
    .ValidateOnStart();

builder.Services
    .AddOptions<DispatcherOptions>()
    .BindConfiguration(DispatcherOptions.SectionName)
    .Validate(
        options => options.ChannelCapacity is >= 16 and <= 65536,
        "DispatcherOptions require ChannelCapacity between 16 and 65536.")
    .ValidateOnStart();

builder.Services.Configure<HostOptions>(options => options.ShutdownTimeout = TimeSpan.FromSeconds(15));

IModule[] modules =
[
    new MeteringModule(),
    new InvoicingModule()
];

foreach (var module in modules)
{
    module.RegisterServices(builder.Services, builder.Configuration);
}

builder.Services.AddSingleton<IReadOnlyList<IModule>>(modules);

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

foreach (var module in modules)
{
    await module.InitializeAsync(app.Services, app.Lifetime.ApplicationStopping);
}

app.MapOpenApi();
app.MapHealthChecks("/health/live");
app.MapHealthChecks("/health/ready");

var apiV1 = app.MapGroup("/api/v1");
foreach (var module in modules)
{
    module.MapEndpoints(apiV1);
}

await app.RunAsync();

public partial class Program;
