using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using FlightWeberviceTbo;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PdfSharp.Fonts;
using TboApiIntegration.Models;
using WebApi.DAL.FlightAPI;
using WebApi.Models.HotelAPi;
using WebApi.PriceHint;
using WebApi.Repositories;
using WebApi.Services;

namespace WebApi.Extensions;

public static class HotelFlightServiceExtensions
{
    public static IServiceCollection AddHotelFlightServices(this IServiceCollection services, IConfiguration configuration)
    {
        // 1. Encoding & Font Setup
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        Newtonsoft.Json.JsonConvert.DefaultSettings = () =>
        {
            var settings = new Newtonsoft.Json.JsonSerializerSettings();
            settings.Converters.Add(new JsonNodeNewtonsoftConverter());
            settings.Converters.Add(new JsonElementNewtonsoftConverter());
            return settings;
        };
        try
        {
            if (GlobalFontSettings.FontResolver == null)
            {
                GlobalFontSettings.FontResolver = new CustomFontResolver();
            }
        }
        catch
        {
            // Already initialized or non-critical
        }

        // 2. Options Binding
        services.AddSingleton<HotelProfileStore>();
        services.AddSingleton<SupplierEnvironmentService>();
        services.AddSingleton<Microsoft.Extensions.Options.IPostConfigureOptions<ApiConfig>, HotelDatabaseOptionsConfigurator>();
        services.Configure<ApiConfig>(options =>
        {
            configuration.GetSection("Tbo:Credentials").Bind(options);
            configuration.GetSection("Tbo:Hotel").Bind(options);
            options.ApplyCredentialMode();
        });
        services.Configure<TboFlightOptions>(options =>
        {
            configuration.GetSection("Tbo:Credentials").Bind(options);
            configuration.GetSection("Tbo:Flight").Bind(options);
        });
        services.Configure<FlightTicketPdfOptions>(configuration.GetSection("FlightTicketPdf"));

        // 3. HTTP Clients
        services.AddHttpClient("TboFlight", client =>
        {
            client.Timeout = Timeout.InfiniteTimeSpan;
            client.DefaultRequestHeaders.AcceptEncoding.ParseAdd("gzip, deflate");
        }).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
        {
            AutomaticDecompression = System.Net.DecompressionMethods.GZip | System.Net.DecompressionMethods.Deflate
        });

        services.AddScoped<IFlightSupplierClient>(serviceProvider =>
        {
            var clientFactory = serviceProvider.GetRequiredService<IHttpClientFactory>();
            var runtime = serviceProvider.GetRequiredService<FlightRuntime>();
            var store = serviceProvider.GetRequiredService<FlightWorkflowStore>();
            var context = serviceProvider.GetRequiredService<IHttpContextAccessor>();
            return new FlightSearchTbo(clientFactory.CreateClient("TboFlight"), runtime.Options,
                (url, json) => store.EventAsync(runtime, context.HttpContext?.TraceIdentifier ?? "SupplierRequest",
                    "Supplier" + new Uri(url).Segments.Last().Trim('/'), "RequestPrepared", json));
        });

        services.AddTransient<HotelSupplierResponseHandler>();
        services.AddHttpClient<ApiClient>(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(60);
        }).AddHttpMessageHandler<HotelSupplierResponseHandler>();

        services.AddHttpClient<HotelBookingDetailService>(client => client.Timeout = TimeSpan.FromSeconds(65)).AddHttpMessageHandler<HotelSupplierResponseHandler>();
        services.AddHttpClient<HotelBookingService>(client => client.Timeout = TimeSpan.FromSeconds(120)).AddHttpMessageHandler<HotelSupplierResponseHandler>();
        services.AddHttpClient<HotelCancelService>(client => client.Timeout = TimeSpan.FromSeconds(120)).AddHttpMessageHandler<HotelSupplierResponseHandler>();
        services.AddHttpClient<HotelPreBookService>(client => client.Timeout = TimeSpan.FromSeconds(35)).AddHttpMessageHandler<HotelSupplierResponseHandler>();
        services.AddHttpClient<HotelVoucherService>(client => client.Timeout = TimeSpan.FromSeconds(65)).AddHttpMessageHandler<HotelSupplierResponseHandler>();
        services.AddHttpClient<TboHotelSearchClient>(client => client.Timeout = TimeSpan.FromSeconds(35)).AddHttpMessageHandler<HotelSupplierResponseHandler>();

        // 4. Core Singletons & Memory Cache
        services.AddSingleton<TokenManager>();
        services.AddSingleton<HotelsClient>();
        services.AddMemoryCache();

        // 5. Data Protection
        var flightKeyPath = configuration["Tbo:Flight:DataProtectionKeyPath"];
        if (!string.IsNullOrWhiteSpace(flightKeyPath))
        {
            services.AddDataProtection()
                .SetApplicationName("HotelFlight");
        }

        // 6. Flight Runtime & Workflow
        services.AddScoped<FlightRuntime>();
        services.AddSingleton<FlightWorkflowStore>();
        services.AddSingleton<FlightTokenProvider>();
        services.AddScoped<FlightWorkflowFilter>();
        services.AddHostedService<FlightReconciliationWorker>();

        // 7. Hotel Supplier Response & Filters
        services.AddScoped<HotelSupplierResponseFilter>();
        services.AddScoped<HotelSyncIdempotencyFilter>();

        // 8. PDF & Coupon Services
        services.AddScoped<IProformaPdfService, ProformaPdfService>();
        services.AddScoped<IHotelInvoicePdfService, HotelInvoicePdfService>();
        services.AddScoped<ICouponValidationService, CouponValidationService>();

        // 9. Sync & Master Services
        services.AddScoped<CountrySyncService>();
        services.AddScoped<CitySyncService>();
        services.AddScoped<HotelSyncService>();
        services.AddScoped<HotelDetailSyncService>();
        services.AddScoped<MasterDataSyncService>();
        services.AddSingleton<HotelReportDb>();
        services.AddScoped<HotelSyncReports>();
        services.AddScoped<HotelSyncJobs>();
        services.AddScoped<HotelSyncOperations>();
        services.AddScoped<HotelBookingReports>();
        services.AddHostedService<HotelSyncWorker>();
        services.AddHostedService<HotelStaticRefreshWorker>();
        services.AddScoped<MasterSyncReportService>();

        // 10. Audit & Repository
        services.AddScoped<HotelBookingAuditRepository>();
        services.AddScoped<IHotelBookingAuditRepository, HotelBookingAuditRepository>();

        // 11. Price Hint Services
        services.AddSingleton<ICurrencyConverter, CurrencyConverter>();
        services.AddSingleton<HotelPriceHintRepository>();
        services.AddScoped<PriceHintUpdateService>();
        services.AddScoped<ITboHotelSearchClient>(sp => sp.GetRequiredService<TboHotelSearchClient>());

        // 12. Hotel Search & Repositories
        services.AddSingleton<HotelSearchRepository>();
        services.AddSingleton<IHotelSearchRepository>(sp => sp.GetRequiredService<HotelSearchRepository>());
        services.AddScoped<HotelSearchService>();
        services.AddScoped<HotelDetailsFacadeService>();
        services.AddScoped<HotelStaticRepository>();
        services.AddScoped<HotelAvailabilityService>();

        // 13. Flight Dal & Audit Writer
        services.AddScoped<GetFlightDal>();
        services.AddScoped<IBookingRepository, BookingRepository>();
        services.AddSingleton<FlightBookingAuditQueue>();
        services.AddSingleton<FlightBookingAuditService>();
        services.AddHostedService<FlightBookingAuditWriter>();

        return services;
    }
}
