using FlightObject;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using WebApi.Services;

namespace WebApi.Controllers.FlightAPI;

public partial class FlightController
{
    private async Task PrepareSsrAsync(List<Passenger> passengers, CommonTbo.generaltbo.FareQuoteResponse quote,
        string tokenId, string traceId, string resultIndex)
    {
        var fields = new[] { "Baggage", "MealDynamic", "SeatDynamic", "Meal", "Seat" };
        var selected = passengers.Any(p => fields.Any(f => typeof(Passenger).GetProperty(f)?.GetValue(p) != null));
        if (!selected && quote.Results?.IsLCC != true) return;
        var json = await ExecuteFlightStageAsync("SSR", tokenId, traceId, resultIndex, quote.Results?.IsLCC,
            _runtime.Journey == "RoundTrip", () => _tbo.GetSSRAsync(new SSRRequest
            { TokenId = tokenId, TraceId = traceId, ResultIndex = resultIndex, EndUserIp = _runtime.Options.EndUserIp }),
            SummarizeSsr, operation: "ValidateSelectedSSR");
        if (string.IsNullOrWhiteSpace(json)) throw new FlightWorkflowException(502, "SSR verification is unavailable.");
        var root = JObject.Parse(json);
        var response = root["Response"] as JObject ?? root;
        if (!selected && response["Error"]?["ErrorCode"]?.Value<int>() == 27 &&
            !HasFareQuoteFlag(quote, "IsSeatMandatory") && !HasFareQuoteFlag(quote, "IsMealMandatory")) return;
        if (response["Error"]?["ErrorCode"]?.Value<int>() is > 0 ||
            response["ResponseStatus"]?.Value<int>() != 1 ||
            response["TraceId"]?.ToString() != traceId)
            throw new FlightWorkflowException(409, "SSR session is invalid. Refresh the search and selections.");
        foreach (var passenger in passengers)
        foreach (var field in fields)
        {
            var property = typeof(Passenger).GetProperty(field)!;
            var value = property.GetValue(passenger);
            var allowed = response[field];
            JToken? token = value == null ? null
                : value is System.Text.Json.JsonElement element ? JToken.Parse(element.GetRawText())
                : value is string text ? JToken.Parse(text) : JToken.FromObject(value);
            if ((token == null || token.Type == JTokenType.Null || token is JArray { Count: 0 }) &&
                quote.Results?.IsLCC == true && !(passenger.PaxType == 3 && field is "Baggage" or "SeatDynamic"))
                token = OfferedDeclineSsr(allowed, field, quote);
            if (token == null || token.Type == JTokenType.Null) continue;
            var items = token is JArray array ? array.OfType<JObject>().ToList()
                : token is JObject singleItem ? new List<JObject> { singleItem } : new();
            var candidates = Objects(allowed).ToList();
            // Round-trip passenger selections can contain both directions. Only retain
            // selections actually offered for this quoted supplier result.
            var relevant = items.Where(item => BelongsToQuote(item, quote)).ToList();
            foreach (var item in relevant)
            {
                if (item["Code"] == null && item["SeatNo"] == null)
                    throw new FlightWorkflowException(400, $"{field} selection has no supplier identity.");
                if (quote.Results?.IsLCC == true && item["Price"] == null)
                    throw new FlightWorkflowException(400, $"{field} selection must include its supplier price.");
                if (!candidates.Any(candidate => item.Properties().All(p => Same(candidate[p.Name], p.Value))))
                    throw new FlightWorkflowException(409, $"{field} selection or price no longer matches the supplier SSR response.");
            }
            property.SetValue(passenger, relevant.Count == 0 ? null : token is JArray ? new JArray(relevant) : relevant[0]);
        }
        var context = new FlightBookRequest { Passengers = passengers, IsLCC = quote.Results!.IsLCC };
        ApplyFareQuoteContext(context, quote);
        var errors = FlightBookingValidator.ValidateRequest(context, quote,
            context.IsLCC ? FlightBookingValidator.ValidationStage.Ticket : FlightBookingValidator.ValidationStage.Book);
        if (errors.Count > 0) throw new FlightWorkflowException(400, string.Join(" ", errors));
    }

    private static JArray? OfferedDeclineSsr(JToken? allowed, string field, CommonTbo.generaltbo.FareQuoteResponse quote)
    {
        var code = field switch { "Baggage" => "NoBaggage", "MealDynamic" => "NoMeal", "SeatDynamic" => "NoSeat", _ => null };
        if (code == null) return null;
        var offered = Objects(allowed).Where(item => item["Code"]?.ToString() == code &&
            item["Price"]?.Value<decimal>() == 0 && BelongsToQuote(item, quote))
            .Distinct(JToken.EqualityComparer).Select(item => item.DeepClone()).ToList();
        return offered.Count == 0 ? null : new JArray(offered);
    }

    private static bool BelongsToQuote(JObject item, CommonTbo.generaltbo.FareQuoteResponse quote)
    {
        var origin = item["Origin"]?.ToString(); var destination = item["Destination"]?.ToString();
        if (string.IsNullOrWhiteSpace(origin) || string.IsNullOrWhiteSpace(destination)) return true;
        var groups = quote.Results?.Segments ?? new();
        return groups.Any(group => group.Any(s => s.Origin?.Airport?.AirportCode == origin && s.Destination?.Airport?.AirportCode == destination)
            || group.FirstOrDefault()?.Origin?.Airport?.AirportCode == origin && group.LastOrDefault()?.Destination?.Airport?.AirportCode == destination);
    }

    private static IEnumerable<JObject> Objects(JToken? token)
    {
        if (token is JObject item) yield return item;
        if (token is JContainer container)
            foreach (var child in container.Children())
                foreach (var nested in Objects(child)) yield return nested;
    }

    private static bool Same(JToken? actual, JToken expected)
    {
        if (actual == null) return expected.Type == JTokenType.Null;
        if (actual.Type is JTokenType.Integer or JTokenType.Float && expected.Type is JTokenType.Integer or JTokenType.Float)
            return actual.Value<decimal>() == expected.Value<decimal>();
        return JToken.DeepEquals(actual, expected);
    }
}
