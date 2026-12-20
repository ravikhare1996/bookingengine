using WebApi.Services;
using Microsoft.AspNetCore.DataProtection;
using FluentAssertions.Common;
using PdfSharp.Fonts;
using TboApiIntegration.Models;
using WebApi.Models.HotelAPi;
using System.Text;
using WebApi.PriceHint; // ?? ADD THIS
using WebApi.DAL.FlightAPI;
using WebApi.Repositories;
using FlightWeberviceTbo;
using Microsoft.Extensions.Options;
var builder = WebApplication.CreateBuilder(args);

// Local secrets are optional and never override deployment environment variables.
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);
builder.Configuration.AddEnvironmentVariables();

// ?? PDFSharp font support (MUST be before PDF usage)
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
GlobalFontSettings.FontResolver = new CustomFontResolver(); // ?? ADD THIS

// Load config
builder.Services.AddSingleton<HotelProfileStore>();
builder.Services.AddSingleton<SupplierEnvironmentService>();
builder.Services.AddSingleton<Microsoft.Extensions.Options.IPostConfigureOptions<ApiConfig>, HotelDatabaseOptionsConfigurator>();
builder.Services.Configure<ApiConfig>(options =>
{
    builder.Configuration.GetSection("Tbo:Credentials").Bind(options);
    builder.Configuration.GetSection("Tbo:Hotel").Bind(options);
    options.ApplyCredentialMode();
});
builder.Services.Configure<TboFlightOptions>(options =>
{
    builder.Configuration.GetSection("Tbo:Credentials").Bind(options);
    builder.Configuration.GetSection("Tbo:Flight").Bind(options);
});

var flightBookingTimeoutSeconds = builder.Configuration.GetValue<int?>("Tbo:Flight:BookingTimeoutSeconds") ?? 300;
builder.Services.Configure<WebApi.Services.FlightTicketPdfOptions>(builder.Configuration.GetSection("FlightTicketPdf"));
builder.Services.AddHttpClient("TboFlight", client =>
{
    // Transport applies the selected database profile's timeout to every request.
    client.Timeout = Timeout.InfiniteTimeSpan;
    client.DefaultRequestHeaders.AcceptEncoding.ParseAdd("gzip, deflate");
}).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
{
    AutomaticDecompression = System.Net.DecompressionMethods.GZip | System.Net.DecompressionMethods.Deflate
});
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
});
builder.Services.AddScoped<IFlightSupplierClient>(serviceProvider =>
{
    var clientFactory = serviceProvider.GetRequiredService<IHttpClientFactory>();
    var runtime = serviceProvider.GetRequiredService<FlightRuntime>();
    var store = serviceProvider.GetRequiredService<FlightWorkflowStore>();
    var context = serviceProvider.GetRequiredService<IHttpContextAccessor>();
    return new FlightSearchTbo(clientFactory.CreateClient("TboFlight"), runtime.Options,
        (url, json) => store.EventAsync(runtime, context.HttpContext?.TraceIdentifier ?? "SupplierRequest",
            "Supplier" + new Uri(url).Segments.Last().Trim('/'), "RequestPrepared", json));
});

builder.Services.AddHttpClient<ApiClient>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(60);
}).AddHttpMessageHandler<HotelSupplierResponseHandler>();

builder.Services.AddSingleton<TokenManager>();
builder.Services.AddSingleton<HotelsClient>();
builder.Services.AddMemoryCache();

// Add services to the container.
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecificOrigins", policy =>
    {
        policy.SetIsOriginAllowed(_ => true)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .WithExposedHeaders("Content-Disposition");
    });
});

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<FlightRuntime>();
builder.Services.AddSingleton<FlightWorkflowStore>();
builder.Services.AddSingleton<FlightTokenProvider>();
builder.Services.AddScoped<FlightWorkflowFilter>();
builder.Services.AddHostedService<FlightReconciliationWorker>();
builder.Services.AddTransient<HotelSupplierResponseHandler>();
builder.Services.AddScoped<HotelSupplierResponseFilter>();
builder.Services.AddControllers(options =>
{
    options.Filters.AddService<FlightWorkflowFilter>();
    options.Filters.AddService<HotelSupplierResponseFilter>();
});
builder.Services.AddDataProtection();
var flightKeyPath = builder.Configuration["Tbo:Flight:DataProtectionKeyPath"];
if (!string.IsNullOrWhiteSpace(flightKeyPath))
    builder.Services.AddDataProtection().PersistKeysToFileSystem(new DirectoryInfo(flightKeyPath)).SetApplicationName("HotelFlight");
builder.Services.AddEndpointsApiExplorer();

// PDF Services
//builder.Services.AddScoped<IPdfService, PdfService>();
builder.Services.AddScoped<IProformaPdfService, ProformaPdfService>();
//builder.Services.AddScoped<ITicketPdfService, TicketPdfService>();
builder.Services.AddScoped<IHotelInvoicePdfService, HotelInvoicePdfService>();

builder.Services.AddScoped<CountrySyncService>();
builder.Services.AddScoped<CitySyncService>();
builder.Services.AddScoped<HotelSyncService>();
builder.Services.AddScoped<HotelDetailSyncService>();
builder.Services.AddScoped<MasterDataSyncService>();
builder.Services.AddSingleton<HotelReportDb>();
builder.Services.AddScoped<HotelSyncReports>();
builder.Services.AddScoped<HotelSyncJobs>();
builder.Services.AddScoped<HotelSyncOperations>();
builder.Services.AddScoped<HotelSyncIdempotencyFilter>();
builder.Services.AddScoped<HotelBookingReports>();
builder.Services.AddHostedService<HotelSyncWorker>();
builder.Services.AddHostedService<HotelStaticRefreshWorker>();
builder.Services.AddScoped<MasterSyncReportService>();
builder.Services.AddScoped<HotelBookingAuditRepository>();
//Hotel PreBook Service
builder.Services.AddHttpClient<HotelBookingDetailService>(client => client.Timeout = TimeSpan.FromSeconds(65)).AddHttpMessageHandler<HotelSupplierResponseHandler>();
builder.Services.AddHttpClient<HotelBookingService>(client => client.Timeout = TimeSpan.FromSeconds(120)).AddHttpMessageHandler<HotelSupplierResponseHandler>();

builder.Services.AddScoped<IHotelBookingAuditRepository, HotelBookingAuditRepository>();
builder.Services.AddHttpClient<HotelCancelService>(client => client.Timeout = TimeSpan.FromSeconds(120)).AddHttpMessageHandler<HotelSupplierResponseHandler>();
builder.Services.AddHttpClient<HotelPreBookService>(client => client.Timeout = TimeSpan.FromSeconds(35)).AddHttpMessageHandler<HotelSupplierResponseHandler>();


builder.Services.AddHttpClient<HotelVoucherService>(client => client.Timeout = TimeSpan.FromSeconds(65)).AddHttpMessageHandler<HotelSupplierResponseHandler>();
builder.Services.AddSwaggerGen(options =>
{
    options.CustomSchemaIds(type => type.FullName);
    options.OperationFilter<HotelSupplierResponseOperationFilter>();
    // Keep legacy singular routes callable, but document one canonical hotel API.
    options.DocInclusionPredicate((_, api) =>
        api.GroupName == null && !(api.RelativePath?.StartsWith("api/hotel/", StringComparison.OrdinalIgnoreCase) == true &&
        api.ActionDescriptor is Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor action &&
        action.MethodInfo.GetCustomAttributes(inherit: true).OfType<Microsoft.AspNetCore.Mvc.HttpPostAttribute>()
            .Any(route => route.Template?.StartsWith("/api/hotels/", StringComparison.OrdinalIgnoreCase) == true)));
});


//price hint update
builder.Services.AddSingleton<ICurrencyConverter, CurrencyConverter>();
builder.Services.AddSingleton<HotelPriceHintRepository>();

builder.Services.AddScoped<PriceHintUpdateService>();
builder.Services.AddHttpClient<TboHotelSearchClient>(client => client.Timeout = TimeSpan.FromSeconds(35)).AddHttpMessageHandler<HotelSupplierResponseHandler>();
builder.Services.AddScoped<ITboHotelSearchClient>(sp => sp.GetRequiredService<TboHotelSearchClient>());

//commented by PanchRaj because provided the multi hotel search provision
//builder.Services.AddHostedService<HotelPriceHintUpdater>();

//hotel search
builder.Services.AddSingleton<HotelSearchRepository>();
builder.Services.AddSingleton<IHotelSearchRepository>(sp => sp.GetRequiredService<HotelSearchRepository>());
builder.Services.AddScoped<HotelSearchService>();
builder.Services.AddScoped<HotelDetailsFacadeService>();
builder.Services.AddScoped<HotelStaticRepository>();
builder.Services.AddScoped<HotelAvailabilityService>();
//flight services
builder.Services.AddScoped<GetFlightDal>();
builder.Services.AddScoped<IBookingRepository, BookingRepository>();
builder.Services.AddSingleton<FlightBookingAuditQueue>();
builder.Services.AddSingleton<FlightBookingAuditService>();
builder.Services.AddHostedService<FlightBookingAuditWriter>();


var app = builder.Build();

app.UseResponseCompression();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowSpecificOrigins");
app.UseAuthorization();

app.MapControllers();

app.Run();
