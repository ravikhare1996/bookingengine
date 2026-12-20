using System.Net;
using System.Text;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;
using WebApi.Models.HotelAPi;
using WebApi.Services;

static class PreBookChecks
{
    public static async Task RunAsync()
    {
        static void Check(bool ok, string name) { if (!ok) throw new Exception(name); Console.WriteLine("PASS: " + name); }
        var handler = new Handler();
        handler.Payload = handler.Payload.Replace("\"CorporateBokingAllowed\":true", "\"CorporateBokingAllowed\":true,\"FutureRule\":true");
        using var http = new HttpClient(handler);
        var credentials = new ApiConfig
        {
            CredentialMode = "Test",
            AgencyCredentials = new() { UserName = "test-user", Password = "test-password" },
            StaticCredentials = new() { UserName = "static-user", Password = "static-password" },
            HotelPreBookUrl = "https://supplier.example/PreBook"
        };
        credentials.ApplyCredentialMode();
        var service = new HotelPreBookService(http, Options.Create(credentials));
        var result = await service.PreBookAsync(new PreBookRequest
        { BookingCode = "fresh-code", ExpectedSellingPrice = 110, ExpectedCurrency = "INR" });
        Check(handler.Auth == "Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes("test-user:test-password")), "PreBook sends Basic Auth");
        var sent = JObject.Parse(handler.Body!);
        Check((string?)sent["BookingCode"] == "fresh-code" && (string?)sent["PaymentMode"] == "Limit" && sent.Properties().Count() == 2,
            "PreBook sends explicit Limit payment mode and excludes client comparison price");
        Check(result.HotelResult[0].Rooms[0].NetAmount == 105.1234m && result.ValidationInfo?.PanCountRequired == 2 &&
            result.HotelResult[0].RateConditions.Count == 1, "net amount precision and booking requirements preserved");
        Check(result.PriceChanged == false && result.VerifiedAtUtc > DateTime.UtcNow.AddMinutes(-1), "matching price verified");
        Check(result.ValidationInfo!.AdditionalFlags["FutureRule"].GetBoolean() &&
            System.Text.Json.JsonSerializer.Serialize(result.ValidationInfo).Contains("FutureRule"), "unknown supplier validation flags preserved in API JSON");
        Check(result.PriceBreakdown?.TotalPayable == 105.1234m && result.PriceBreakdown.BaseFare == null && result.PriceBreakdown.Currency == "INR", "price breakdown preserves net precision without invented base fare");
        handler.Payload = handler.Payload.Replace("\"ValidationInfo\"", "\"LastCancellationDeadline\":\"2027-04-11 23:59:59\",\"ValidationInfo\"");
        result = await service.PreBookAsync("fresh-code");
        Check(result.LastCancellationDeadline == "2027-04-11 23:59:59", "root LastCancellationDeadline alias is preserved from PreBook");
        result = await service.PreBookAsync(new PreBookRequest { BookingCode = "fresh-code", ExpectedSellingPrice = 100, ExpectedCurrency = "INR" });
        Check(result.PriceChanged == true, "changed selling price flagged");
        result = await service.PreBookAsync("fresh-code");
        Check(result.PriceChanged == null, "no comparison does not imply unchanged price");
        handler.Payload = "{\"Status\":{\"Code\":400,\"Description\":\"expired\"}}";
        try { await service.PreBookAsync("old-code"); throw new Exception("business failure was hidden"); }
        catch (HotelPreBookException) { Console.WriteLine("PASS: HTTP 200 supplier failure rejected"); }
        handler.Payload = """{"Status":{"Code":300,"Description":"Insufficient Balance."}}""";
        try { await service.PreBookAsync("fresh-code"); throw new Exception("insufficient balance accepted"); }
        catch (HotelPreBookException ex)
        { Check(ex.ErrorCode == "HOTEL_SUPPLIER_INSUFFICIENT_BALANCE" && ex.SupplierStatus == 300 && ex.SupplierHttpStatus == 200,
            "supplier balance failure distinguished from stale offers"); }
        var controller = new WebApi.Controllers.HotelAPi.HotelPreBookController(service,
            Microsoft.Extensions.Logging.Abstractions.NullLogger<WebApi.Controllers.HotelAPi.HotelPreBookController>.Instance)
        { ControllerContext = new Microsoft.AspNetCore.Mvc.ControllerContext { HttpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext() } };
        var action = (Microsoft.AspNetCore.Mvc.ObjectResult)await controller.PreBook(new PreBookRequest { BookingCode = "fresh-code" }, default);
        var problem = (Microsoft.AspNetCore.Mvc.ProblemDetails)action.Value!;
        Check(action.StatusCode == 502 && (string?)problem.Extensions["errorCode"] == "HOTEL_SUPPLIER_INSUFFICIENT_BALANCE" &&
            (int?)problem.Extensions["supplierStatus"] == 300 && problem.Extensions.ContainsKey("traceId"), "Network response exposes balance failure and trace");
        handler.StatusCode = HttpStatusCode.Unauthorized;
        try { await service.PreBookAsync("fresh-code"); throw new Exception("HTTP failure accepted"); }
        catch (HotelPreBookException ex)
        { Check(ex.ErrorCode == "HOTEL_PREBOOK_HTTP_ERROR" && ex.SupplierHttpStatus == 401, "supplier HTTP authentication failure distinguished"); }
        handler.StatusCode = HttpStatusCode.OK;
        handler.Payload = "not-json";
        action = (Microsoft.AspNetCore.Mvc.ObjectResult)await controller.PreBook(new PreBookRequest { BookingCode = "fresh-code" }, default);
        problem = (Microsoft.AspNetCore.Mvc.ProblemDetails)action.Value!;
        Check((string?)problem.Extensions["errorCode"] == "HOTEL_PREBOOK_INVALID_RESPONSE", "malformed supplier response distinguished");
        handler.Payload = "{\"Status\":{\"Code\":200},\"HotelResult\":[]}";
        try { await service.PreBookAsync("code"); throw new Exception("empty offer accepted"); }
        catch (HotelPreBookException) { Console.WriteLine("PASS: empty PreBook offer rejected"); }
        try { await service.PreBookAsync(" "); throw new Exception("blank booking code accepted"); }
        catch (System.ComponentModel.DataAnnotations.ValidationException) { Console.WriteLine("PASS: blank booking code rejected"); }
    }
    private class Handler : HttpMessageHandler
    {
        public string? Auth, Body;
        public HttpStatusCode StatusCode = HttpStatusCode.OK;
        public string Payload = """
        {"Status":{"Code":200},"HotelResult":[{"HotelCode":"123","Currency":"INR","RateConditions":["Check in at 2 PM"],"Rooms":[{"BookingCode":"fresh-code","TotalFare":100,"RecommendedSellingRate":"110","NetAmount":105.1234,"Name":["Room A","Room B"],"Supplements":[[{"Index":1,"Type":"AtProperty","Price":5,"Currency":"INR"}]]}]}],"ValidationInfo":{"PanMandatory":true,"PanCountRequired":2,"CorporateBokingAllowed":true}}
        """;
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            Auth = request.Headers.Authorization?.ToString(); Body = await request.Content!.ReadAsStringAsync(ct);
            return new HttpResponseMessage(StatusCode) { Content = new StringContent(Payload, Encoding.UTF8, "application/json") };
        }
    }
}

