using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Globalization;
using ALNASA.PORTAL.Common;
using ALNASA.PORTAL.UI;
using ALNASA.PORTAL.UI.Infrastructure;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PdfSharp.Fonts;
using WebApi.Extensions;
using WebApi.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

var protection = builder.Services.AddDataProtection()
    .SetApplicationName("ALNASA.PORTAL.Net8")
    .PersistKeysToFileSystem(new DirectoryInfo(Path.Combine(builder.Environment.ContentRootPath, "App_Data", "DataProtection")));
if (OperatingSystem.IsWindows()) protection.ProtectKeysWithDpapi();

var contentRoot = builder.Environment.ContentRootPath;
var legacyConfig = Environment.GetEnvironmentVariable("ALNASA_LEGACY_CONFIG");
if (string.IsNullOrEmpty(legacyConfig))
{
    if (File.Exists(Path.Combine(contentRoot, "Web.config")))
        legacyConfig = Path.Combine(contentRoot, "Web.config");
    else if (File.Exists(Path.GetFullPath(Path.Combine(contentRoot, "../../ALNASA.PORTAL.UI/Web.config"))))
        legacyConfig = Path.GetFullPath(Path.Combine(contentRoot, "../../ALNASA.PORTAL.UI/Web.config"));
}
if (!string.IsNullOrEmpty(legacyConfig) && File.Exists(legacyConfig))
    builder.Configuration.AddInMemoryCollection(PortalSettings.ImportLegacy(legacyConfig));

// Configuration files
builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
builder.Configuration.AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true);
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);
var fallbackEnvSettings = Path.GetFullPath(Path.Combine(contentRoot, $"../../ALNASA.PORTAL.UI/appsettings.{builder.Environment.EnvironmentName}.json"));
if (File.Exists(fallbackEnvSettings))
    builder.Configuration.AddJsonFile(fallbackEnvSettings, optional: true);
var fallbackAppSettings = Path.GetFullPath(Path.Combine(contentRoot, "../../HotelFlight/WebApi/appsettings.json"));
if (File.Exists(fallbackAppSettings))
    builder.Configuration.AddJsonFile(fallbackAppSettings, optional: true);
var fallbackLocalSettings = Path.GetFullPath(Path.Combine(contentRoot, "../../HotelFlight/WebApi/appsettings.Local.json"));
if (File.Exists(fallbackLocalSettings))
    builder.Configuration.AddJsonFile(fallbackLocalSettings, optional: true);

builder.Configuration.AddEnvironmentVariables().AddCommandLine(args);
PortalSettings.Initialize(builder.Configuration);
PortalConfiguration.Initialize(builder.Configuration);

// Sync AppSettings into ConfigurationManager.AppSettings for legacy compatibility
try
{
    foreach (var item in builder.Configuration.GetSection("AppSettings").GetChildren())
    {
        if (!string.IsNullOrEmpty(item.Key) && item.Value != null)
        {
            System.Configuration.ConfigurationManager.AppSettings[item.Key] = item.Value;
        }
    }
}
catch { }

var fileRoot = builder.Configuration["Portal:FileRoot"];
if (string.IsNullOrEmpty(fileRoot))
{
    fileRoot = Directory.Exists(Path.Combine(contentRoot, "Content")) ? contentRoot : Path.GetFullPath(Path.Combine(contentRoot, "../../ALNASA.PORTAL.UI"));
}
fileRoot = Path.GetFullPath(fileRoot);
builder.Services.PostConfigure<Microsoft.AspNetCore.SystemWebAdapters.SystemWebAdaptersOptions>(options =>
{
    options.ApplicationPhysicalPath = fileRoot;
    options.AppDomainAppPath = fileRoot;
});

var fontDirectory = builder.Configuration["Reports:FontDirectory"];
if (string.IsNullOrEmpty(fontDirectory) && OperatingSystem.IsWindows())
    fontDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Fonts");
if (!string.IsNullOrEmpty(fontDirectory))
{
    try { GlobalFontSettings.FontResolver = new PortalFontResolver(fontDirectory); } catch { }
}

builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.Cookie.Name = ".ALNASA.Portal.Net8.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.IdleTimeout = TimeSpan.FromMinutes(20);
});
builder.Services.AddSystemWebAdapters().AddJsonSessionSerializer(SessionRegistration.Configure).AddWrappedAspNetCoreSession();
builder.Services.AddAntiforgery(options => options.HeaderName = "X-Flight-CSRF");
builder.Services.AddResponseCompression();

// Register Hotel & Flight Services
builder.Services.AddHotelFlightServices(builder.Configuration);

// CORS support
var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>() ?? Array.Empty<string>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecificOrigins", policy =>
    {
        if (allowedOrigins.Length > 0)
        {
            policy.WithOrigins(allowedOrigins)
                .AllowAnyHeader()
                .AllowAnyMethod()
                .WithExposedHeaders("Content-Disposition");
        }
        else
        {
            policy.SetIsOriginAllowed(_ => true)
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials()
                .WithExposedHeaders("Content-Disposition");
        }
    });
});

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<ExceptionHandler>();
    options.Filters.AddService<FlightWorkflowFilter>();
    options.Filters.AddService<HotelSupplierResponseFilter>();
})
.AddApplicationPart(typeof(MVCGrid.Web.MVCGridController).Assembly)
.AddApplicationPart(typeof(WebApi.Controllers.HotelAPi.MasterSyncReportController).Assembly)
.AddControllersAsServices()
.AddNewtonsoftJson(options =>
{
    options.SerializerSettings.Converters.Add(new WebApi.Services.JsonNodeNewtonsoftConverter());
    options.SerializerSettings.Converters.Add(new WebApi.Services.JsonElementNewtonsoftConverter());
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.CustomSchemaIds(type => type.FullName);
});

builder.Services.AddSingleton<Microsoft.AspNetCore.Mvc.Routing.IUrlHelperFactory, PortalUrlHelperFactory>();
builder.Services.Configure<Microsoft.AspNetCore.Mvc.Razor.RazorViewEngineOptions>(options =>
{
    foreach (var area in new[] { "Finance", "Sales", "HR", "Travel", "Portal" })
        options.ViewLocationFormats.Add("/Areas/" + area + "/Views/{1}/{0}.cshtml");
});
builder.Services.Configure<Microsoft.AspNetCore.Server.Kestrel.Core.KestrelServerOptions>(options => options.AllowSynchronousIO = true);
builder.Services.Configure<Microsoft.AspNetCore.Builder.IISServerOptions>(options => options.AllowSynchronousIO = true);

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Account/Error");
}
app.UseStatusCodePages();
app.UseResponseCompression();
app.UseStaticFiles();
if (Directory.Exists(fileRoot))
{
    foreach (var folder in new[] { "Content", "scripts", "CompanyLogos", "CompanyFiles", "UserFiles", "EmployeePhotos", "Downloads" })
    {
        var path = Path.Combine(fileRoot, folder);
        if (Directory.Exists(path)) app.UseStaticFiles(new StaticFileOptions { FileProvider = new PhysicalFileProvider(path), RequestPath = "/" + folder });
    }
}
app.UseRouting();
app.UseCors("AllowSpecificOrigins");
app.UseSession();
app.UseSystemWebAdapters();
app.Use(async (context, next) =>
{
    var session = System.Web.HttpContext.Current.Session;
    if (session != null && session["lang"] == null) session["lang"] = "en";
    var language = Convert.ToString(session?["lang"]);
    if (language != "ar" && language != "en") language = "en";
    CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(language);
    CultureInfo.CurrentCulture = CultureInfo.CreateSpecificCulture(language);
    MVCGridConfig.RegisterGrids();
    await next();
});
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/health", () => Results.Ok(new { status = "ok", framework = ".NET 8", mode = "unified-single-host" }));
app.MapGet("/", () => Results.Redirect("/B2C/Home"));
app.Map("/MVCGridHandler.axd/{**path}", () => new MVCGrid.Web.MVCGridHandler().ProcessRequest(System.Web.HttpContext.Current)).RequireSystemWebAdapterSession();

// All WebApi and MVC Controllers mapped in-process
app.MapControllers();

app.MapControllerRoute("agent_root", "Agent/{action=Login}/{id?}", defaults: new { area = "Portal", controller = "Agent" }).RequireSystemWebAdapterSession();
app.MapControllerRoute("areas", "{area:exists}/{controller}/{action}/{id?}").RequireSystemWebAdapterSession();
app.MapControllerRoute("custom", "{controller}/{action}/{param1}/{param2}").RequireSystemWebAdapterSession();
app.MapControllerRoute("default", "{controller=B2C}/{action=Home}/{id?}").RequireSystemWebAdapterSession();

app.Run();

public partial class Program { }
