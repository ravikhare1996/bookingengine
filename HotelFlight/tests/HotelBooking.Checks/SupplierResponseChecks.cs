using System.Net;
using System.Reflection;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using WebApi.Controllers.HotelAPi;
using WebApi.Models.HotelAPi;
using WebApi.Services;

static class SupplierResponseChecks
{
    public static async Task RunAsync()
    {
        var coverageFilter = new HotelSupplierResponseFilter(Options.Create(new JsonOptions()), NullLogger<HotelSupplierResponseFilter>.Instance);
        var hotelControllers = typeof(HotelPreBookController).Assembly.GetTypes().Where(t =>
            typeof(ControllerBase).IsAssignableFrom(t) && !t.IsAbstract &&
            string.Equals(t.Namespace, "WebApi.Controllers.HotelAPi", StringComparison.OrdinalIgnoreCase)).ToArray();
        Check(hotelControllers.Any(t => t.Name == "HotelCouponController"), "Coupon/pre-book-validate controller missing from coverage audit");
        foreach (var type in hotelControllers)
        {
            var actionContext = new ActionContext(new DefaultHttpContext(), new RouteData(), new ControllerActionDescriptor
            { ControllerTypeInfo = type.GetTypeInfo() });
            await coverageFilter.OnResourceExecutionAsync(new ResourceExecutingContext(actionContext, new List<IFilterMetadata>(), new List<IValueProviderFactory>()), async () =>
            {
                using var http = new HttpClient(new HotelSupplierResponseHandler(new HttpContextAccessor { HttpContext = actionContext.HttpContext })
                { InnerHandler = new Reply("{\"Original\":true}", HttpStatusCode.OK) });
                using var reply = await http.GetAsync("https://supplier.example/PreBook");
                var output = await Render(coverageFilter, actionContext, new OkObjectResult(new { ok = true }));
                Check(output.GetProperty("tboResponses").GetArrayLength() == 1, "Supplier capture missing for " + type.FullName);
                return new ResourceExecutedContext(actionContext, new List<IFilterMetadata>());
            });
        }
        Console.WriteLine($"Hotel controller capture coverage passed: {hotelControllers.Length} controllers, including coupon/pre-book-validate.");
        // Exercise the real HttpClient handler, service, controller and MVC filters together.
        foreach (var method in new[] { "PreBook", "book", "Getbookingdetail", "GenerateVoucher", "SendChangeRequest", "GetChangeRequestStatus", "Search" })
        {
            var body = """{"Status":{"Code":300,"Description":"Insufficient Balance."},"Unknown":{"Value":19944.15216771123456789,"Null":null},"BookResult":{"Error":{"ErrorCode":5,"ErrorMessage":"Original error"}}}""";
            await CheckCapture(method, body, HttpStatusCode.OK);
        }
        await CheckCapture("PreBook", "<html>upstream unavailable</html>", HttpStatusCode.BadGateway);
        await CheckCapture("PreBook", "{invalid", HttpStatusCode.OK);
        await CheckCapture("PreBook", "", HttpStatusCode.ServiceUnavailable);

        var accessor = new HttpContextAccessor { HttpContext = new DefaultHttpContext() };
        var action = Context(accessor.HttpContext);
        var filter = new HotelSupplierResponseFilter(Options.Create(new JsonOptions()), NullLogger<HotelSupplierResponseFilter>.Instance);
        var resources = new ResourceExecutingContext(action, new List<IFilterMetadata>(), new List<IValueProviderFactory>());
        await filter.OnResourceExecutionAsync(resources, async () =>
        {
            using var http = new HttpClient(new HotelSupplierResponseHandler(accessor)
            { InnerHandler = new Reply("""{"Status":{"Code":300,"Description":"Insufficient Balance."},"Extra":"unchanged"}""", HttpStatusCode.OK) });
            var service = new HotelPreBookService(http, Options.Create(new ApiConfig
            { UserName = "test", Password = "test", HotelPreBookUrl = "https://supplier.example/PreBook" }));
            var controller = new HotelPreBookController(service, NullLogger<HotelPreBookController>.Instance)
            { ControllerContext = new ControllerContext(action) };
            var result = await controller.PreBook(new PreBookRequest { BookingCode = "offer" }, default);
            var output = await Render(filter, action, result);
            Check(output.GetProperty("errorCode").GetString() == "HOTEL_SUPPLIER_INSUFFICIENT_BALANCE", "Backend guard lost");
            Check(output.GetProperty("tboResponses")[0].GetProperty("body").GetProperty("Extra").GetString() == "unchanged", "Original supplier error lost");
            Check(((ObjectResult)result).StatusCode == 502, "Supplier HTTP 200 must not bypass failed offer guard");
            return new ResourceExecutedContext(action, new List<IFilterMetadata>()) { Result = result };
        });

        // Each concurrent inbound request has an independent collector, even when handlers are pooled.
        await Task.WhenAll(Enumerable.Range(0, 12).Select(i => CheckCapture("Search", $$"""{"Request":{{i}}}""", HttpStatusCode.OK)));
        var empty = await Render(filter, Context(new DefaultHttpContext()), new BadRequestObjectResult(new { message = "Validation failed" }));
        Check(empty.GetProperty("tboResponses").GetArrayLength() == 0, "No supplier call must not fabricate a response");
        Console.WriteLine("Hotel original supplier response checks passed (methods, errors, precision, parallel request isolation and no-call responses).");
    }

    private static async Task CheckCapture(string method, string body, HttpStatusCode status)
    {
        var accessor = new HttpContextAccessor { HttpContext = new DefaultHttpContext() };
        var action = Context(accessor.HttpContext);
        var filter = new HotelSupplierResponseFilter(Options.Create(new JsonOptions()), NullLogger<HotelSupplierResponseFilter>.Instance);
        await filter.OnResourceExecutionAsync(new ResourceExecutingContext(action, new List<IFilterMetadata>(), new List<IValueProviderFactory>()), async () =>
        {
            using var http = new HttpClient(new HotelSupplierResponseHandler(accessor) { InnerHandler = new Reply(body, status) });
            // Multiple calls in one inbound request (e.g. PreBook + Book) must all survive.
            for (var i = 0; i < 2; i++)
            {
                using var response = await http.PostAsync("https://supplier.example/" + method, new StringContent("{}"));
                Check(await response.Content.ReadAsStringAsync() == body, "Capture consumed supplier response");
            }
            var output = await Render(filter, action, new OkObjectResult(new { existingUiField = "preserved" }));
            Check(output.GetProperty("existingUiField").GetString() == "preserved", "Existing UI fields changed");
            var captures = output.GetProperty("tboResponses");
            Check(captures.GetArrayLength() == 2, "Multiple supplier calls lost");
            var entry = captures[0];
            Check(entry.GetProperty("method").GetString() == method && entry.GetProperty("httpStatus").GetInt32() == (int)status, "Supplier metadata changed");
            try
            {
                using var original = JsonDocument.Parse(body);
                Check(entry.GetProperty("body").GetRawText() == original.RootElement.GetRawText(), "Supplier casing, unknown fields or numeric precision changed");
            }
            catch (JsonException)
            { Check(entry.GetProperty("rawBody").GetString() == body, "Non-JSON response lost"); }
            return new ResourceExecutedContext(action, new List<IFilterMetadata>());
        });
    }

    private static ActionContext Context(HttpContext http) => new(http, new RouteData(), new ControllerActionDescriptor
    { ControllerTypeInfo = typeof(HotelPreBookController).GetTypeInfo() });

    private static async Task<JsonElement> Render(HotelSupplierResponseFilter filter, ActionContext action, IActionResult result)
    {
        var context = new ResultExecutingContext(action, new List<IFilterMetadata>(), result, new object());
        await filter.OnResultExecutionAsync(context, () => Task.FromResult(new ResultExecutedContext(action, new List<IFilterMetadata>(), context.Result, new object())));
        return JsonSerializer.SerializeToElement(((ObjectResult)context.Result).Value);
    }
    private static void Check(bool condition, string message) { if (!condition) throw new Exception(message); }
    private sealed class Reply(string body, HttpStatusCode status) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(new HttpResponseMessage(status) { Content = new StringContent(body) });
    }
}
