using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using WebApi.Services;

// Local operator bridge only: never exposes a supplier session over HTTP or in console logs.
// Direct diagnostic mutations use the same owned, atomic itinerary reservation as the API.
try
{
    var input = JObject.Parse(await Console.In.ReadToEndAsync());
    var root = Path.GetFullPath(input.Value<string>("root")!);
    var configuration = new ConfigurationBuilder().SetBasePath(Path.Combine(root, "WebApi"))
        .AddJsonFile("appsettings.json").AddJsonFile("appsettings.Development.json", true)
        .AddJsonFile("appsettings.Local.json", true).AddEnvironmentVariables().Build();
    var keyPath = configuration["Tbo:Flight:DataProtectionKeyPath"]
        ?? throw new InvalidOperationException("Persistent server key path is required.");
    var protection = DataProtectionProvider.Create(new DirectoryInfo(keyPath), options => options.SetApplicationName("HotelFlight"));
    var store = new FlightWorkflowStore(configuration, protection);
    var runtime = new FlightRuntime { Journey = "OneWay", RequestKey = input.Value<string>("runId") };
    await using (var connection = await store.OpenAsync())
    await using (var command = FlightWorkflowStore.Command(connection,
        "SELECT OwnerId FROM dbo.FlightApiClients WHERE TokenHash=@hash AND IsEnabled=1 AND (ExpiresUtc IS NULL OR ExpiresUtc>SYSUTCDATETIME())",
        ("@hash", FlightPrivacy.Hash(input.Value<string>("apiBearerToken") ?? ""))))
    {
        runtime.Owner = await command.ExecuteScalarAsync() as string
            ?? throw new InvalidOperationException("An enabled server API client is required.");
    }
    await store.LoadProfileAsync(runtime, input.Value<int?>("profileId"), input.Value<int?>("profileVersion"));
    if (runtime.Environment != "Test") throw new InvalidOperationException("Direct diagnostics are Test-only.");
    var mode = input.Value<string>("mode");
    if (mode == "prepare")
    {
        string? authentication;
        await using (var connection = await store.OpenAsync())
        await using (var command = FlightWorkflowStore.Command(connection,
            "SELECT AuthenticationProtected FROM dbo.FlightSupplierTokens WHERE ProfileId=@id AND ProfileVersion=@version AND ExpiresUtc>SYSUTCDATETIME() AND InvalidatedUtc IS NULL",
            ("@id", runtime.ProfileId), ("@version", runtime.ProfileVersion)))
            authentication = await command.ExecuteScalarAsync() as string;
        if (authentication == null) throw new InvalidOperationException("Initialize the existing managed session through the API first.");
        var token = JObject.Parse(store.Unprotect(authentication)).Value<string>("TokenId");
        if (string.IsNullOrWhiteSpace(token) || token.StartsWith("session:")) throw new InvalidOperationException("Managed supplier session is unavailable.");
        string Endpoint(string url, string action) => string.IsNullOrWhiteSpace(url) ? runtime.Options.BaseUrl.TrimEnd('/') + "/" + action : url;
        Console.Write(JsonConvert.SerializeObject(new {
            ok=true, profileId=runtime.ProfileId, profileVersion=runtime.ProfileVersion, environment=runtime.Environment,
            supplierToken=token, endUserIp=runtime.Options.EndUserIp,
            searchUrl=Endpoint(runtime.Options.SearchUrl,"Search"), fareRuleUrl=Endpoint(runtime.Options.FareRuleUrl,"FareRule"),
            fareQuoteUrl=Endpoint(runtime.Options.FareQuoteUrl,"FareQuote"), ssrUrl=Endpoint(runtime.Options.SsrUrl,"SSR"),
            ticketUrl=Endpoint(runtime.Options.TicketUrl,"Ticket"), detailsUrl=Endpoint(runtime.Options.GetBookingDetailsUrl,"GetBookingDetails")
        }));
    }
    else if (mode == "reserve")
    {
        var body = (JObject)input["body"]!;
        var trace = body.Value<string>("TraceId")!;
        var index = body.Value<string>("ResultIndex")!;
        var quote = input["quote"]!.ToObject<CommonTbo.generaltbo.FareQuoteResponse>()!;
        var rules = input["rules"]!["Response"]!;
        if (quote.ResponseStatus != 1 || quote.Error?.ErrorCode is > 0 || quote.Results?.IsLCC != true ||
            quote.TraceId != trace || quote.Results.ResultIndex != index || quote.IsPriceChanged ||
            rules.Value<int>("ResponseStatus") != 1 || rules["Error"]?.Value<int>("ErrorCode") is > 0 || rules.Value<string>("TraceId") != trace)
            throw new InvalidOperationException("Fresh matching LCC quote and fare rules are required.");
        if (quote.Results.Segments.SelectMany(group => group).Any(segment => segment.Origin?.Airport?.CountryCode != "IN" || segment.Destination?.Airport?.CountryCode != "IN"))
            throw new InvalidOperationException("This diagnostic only permits domestic Test itineraries.");
        var request = body.ToObject<FlightObject.FlightBookRequest>()!;
        request.IsLCC = true; request.AirlineCode = quote.Results.AirlineCode;
        var errors = WebApi.Controllers.FlightAPI.FlightBookingValidator.ValidateRequest(request, quote);
        if (errors.Count > 0) throw new InvalidOperationException("Passenger/quote requirements failed: " + string.Join(" ", errors));
        runtime.TraceId = trace;
        runtime.Request = body;
        runtime.VerifiedFareRules = input["rules"]!.ToString(Formatting.None);
        runtime.QuotedItineraries[index] = FlightItineraryIdentity.FromQuote(quote);
        await store.SaveSearchAsync(runtime, trace, JsonConvert.SerializeObject(new[] { index }));
        var attempt = await store.BeginAttemptAsync(runtime, "Ticket", trace, index, null, body.ToString(Formatting.None));
        await store.EventAsync(runtime, input.Value<string>("runId")!, "DirectPostmanTicket", "RequestPrepared", body.ToString(Formatting.None), attempt);
        Console.Write(JsonConvert.SerializeObject(new { ok=true, attemptId=attempt, traceId=trace }));
    }
    else if (mode == "complete")
    {
        var id = input.Value<long>("attemptId");
        await using (var connection = await store.OpenAsync())
        await using (var command = FlightWorkflowStore.Command(connection,
            "SELECT COUNT(*) FROM dbo.FlightSupplierAttempts WHERE Id=@id AND OwnerId=@owner AND ProfileId=@profile AND State='InProgress'",
            ("@id", id), ("@owner", runtime.Owner), ("@profile", runtime.ProfileId)))
            if (Convert.ToInt32(await command.ExecuteScalarAsync()) != 1) throw new InvalidOperationException("Owned in-progress diagnostic attempt required.");
        var raw = input["response"] ?? new JObject();
        var envelope = raw["Response"] ?? raw;
        var data = envelope["Response"];
        var error = envelope["Error"]?.Value<int>("ErrorCode") ?? 0;
        var pnr = data?.Value<string>("PNR");
        var bookingId = data?.Value<int?>("BookingId");
        var success = error == 0 && envelope.Value<int?>("ResponseStatus") == 1 && !string.IsNullOrWhiteSpace(pnr);
        await store.CompleteAttemptAsync(id, success ? "PendingVerification" : "Unknown", pnr, bookingId, raw.ToString(Formatting.None));
        await store.EventAsync(runtime, input.Value<string>("runId")!, "DirectPostmanTicket", success ? "PendingVerification" : "Unknown", raw.ToString(Formatting.None), id);
        Console.Write(JsonConvert.SerializeObject(new { ok=true, state=success ? "PendingVerification" : "Unknown", pnr, bookingId, errorCode=error }));
    }
    else throw new InvalidOperationException("Unknown diagnostic mode.");
}
catch (Exception error)
{
    Console.Write(JsonConvert.SerializeObject(new { ok=false, message=error is InvalidOperationException or FlightWorkflowException ? error.Message : "Diagnostic blocked: " + error.GetType().Name }));
    Environment.ExitCode = 1;
}
