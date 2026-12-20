using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace WebApi.Services;

/// <summary>Runs before model binding/controller creation. Supplier tokens never come from the caller.</summary>
public sealed class FlightWorkflowFilter(FlightRuntime runtime, FlightWorkflowStore store,
    FlightTokenProvider tokens, ILogger<FlightWorkflowFilter> logger) : IAsyncResourceFilter, IOrderedFilter
{
    public int Order => int.MinValue;

    public async Task OnResourceExecutionAsync(ResourceExecutingContext context, ResourceExecutionDelegate next)
    {
        if (context.ActionDescriptor is not ControllerActionDescriptor descriptor ||
            descriptor.ControllerTypeInfo.Namespace != "WebApi.Controllers.FlightAPI") { await next(); return; }
        var http = context.HttpContext;
        var action = descriptor.ActionName;
        // Public reference data (cities and countries) does not require authentication
        if ((action.StartsWith("GetFlight") && action.EndsWith("Cities")) || action is "SearchCountry" or "search-country" or "GetCountries" or "Country" or "country") { await next(); return; }
        try
        {
            // The repository has no existing application login scheme. Use revocable hashed API credentials;
            // callers must be trusted servers, with a separate credential per ownership boundary.
            var header = http.Request.Headers.Authorization.ToString();
            if (!header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                throw new FlightWorkflowException(401, "Flight API authentication is required.");
            var credential = header[7..].Trim();
            await using (var connection = await store.OpenAsync(http.RequestAborted))
            await using (var command = FlightWorkflowStore.Command(connection, """
                SELECT OwnerId,IsAdmin FROM dbo.FlightApiClients
                WHERE TokenHash=@hash AND IsEnabled=1 AND (ExpiresUtc IS NULL OR ExpiresUtc>SYSUTCDATETIME())
                """, ("@hash", FlightPrivacy.Hash(credential))))
            await using (var reader = await command.ExecuteReaderAsync(http.RequestAborted))
            {
                if (!await reader.ReadAsync(http.RequestAborted)) throw new FlightWorkflowException(401, "Invalid flight API credentials.");
                runtime.Owner = reader.GetString(0); runtime.IsAdmin = reader.GetBoolean(1);
            }
            // Legacy sample generators are not booking documents. Never serve them as real tickets/invoices.
            if (descriptor.ControllerName == "FlightInvoice")
                throw new FlightWorkflowException(410, "Sample document endpoint retired. Use the booking-specific document endpoint.");
            if (descriptor.ControllerName is "FlightOperations" or "ETicket") { await next(); return; }
            if (new[] { "SearchTickets", "Logout", "GetAgencyBalance", "CheckCancellationStatus" }.Contains(action) && !runtime.IsAdmin)
                throw new FlightWorkflowException(403, "This flight operation requires an administrator credential.");
            if (action.StartsWith("GetFlight") && action.EndsWith("Cities")) { await next(); return; }

            JObject? body = null;
            if (http.Request.ContentType?.Contains("json", StringComparison.OrdinalIgnoreCase) == true)
            {
                http.Request.EnableBuffering();
                using var reader = new StreamReader(http.Request.Body, Encoding.UTF8, leaveOpen: true);
                var json = await reader.ReadToEndAsync(http.RequestAborted);
                http.Request.Body.Position = 0;
                if (!string.IsNullOrWhiteSpace(json)) body = JObject.Parse(json);
            }
            runtime.Request = body;
            runtime.RequestKey = http.Request.Headers["Idempotency-Key"].ToString();
            if (runtime.RequestKey?.Length > 100) throw new FlightWorkflowException(400, "Idempotency-Key is too long.");
            var trace = Read(body, "TraceId");
            var pnr = Read(body, "PNR") ?? http.Request.RouteValues["pnr"]?.ToString();
            var bookingId = Read(body, "BookingId");
            int? profileId = null, version = null;
            var hasExistingBooking = !string.IsNullOrWhiteSpace(pnr) || !string.IsNullOrWhiteSpace(bookingId);
            if (hasExistingBooking)
            {
                await using var connection = await store.OpenAsync(http.RequestAborted);
                await using var command = FlightWorkflowStore.Command(connection, """
                    SELECT TOP(1) ProfileId,ProfileVersion,JourneyType,TraceId,Stage,State FROM dbo.FlightSupplierAttempts
                    WHERE OwnerId=@owner AND (@pnr IS NULL OR PNR=@pnr)
                      AND (@booking IS NULL OR SupplierBookingId=TRY_CONVERT(int,@booking))
                      AND (@trace IS NULL OR TraceId=@trace) ORDER BY Id DESC
                    """, ("@owner", runtime.Owner), ("@pnr", pnr), ("@booking", bookingId), ("@trace", trace));
                await using var reader = await command.ExecuteReaderAsync(http.RequestAborted);
                if (!await reader.ReadAsync(http.RequestAborted))
                    throw new FlightWorkflowException(404, "Booking not found for this API owner. Legacy bookings require an audited ownership import.");
                profileId = reader.GetInt32(0); version = reader.GetInt32(1); runtime.Journey = reader.GetString(2);
                trace ??= reader.IsDBNull(3) ? null : reader.GetString(3);
                if (body != null && trace != null) Set(body, "TraceId", trace);
                if (action == "ConfirmTicket")
                {
                    if (reader.GetString(4) != "Book")
                        throw new FlightWorkflowException(409, "Ticket issuance already has an attempt. Retrieve its status before any further mutation.");
                    if (body != null) { Set(body, "IsLCC", false); Set(body, "ResultIndex", null); }
                }
            }
            else if (!string.IsNullOrWhiteSpace(trace))
            {
                await using var connection = await store.OpenAsync(http.RequestAborted);
                await using var command = FlightWorkflowStore.Command(connection, """
                    SELECT ProfileId,ProfileVersion,JourneyType,SelectionJson,ExpiresUtc FROM dbo.FlightSearchSessions
                    WHERE TraceId=@trace AND OwnerId=@owner
                    """, ("@trace", trace), ("@owner", runtime.Owner));
                await using var reader = await command.ExecuteReaderAsync(http.RequestAborted);
                if (!await reader.ReadAsync(http.RequestAborted)) throw new FlightWorkflowException(404, "Search session not found for this API owner.");
                profileId = reader.GetInt32(0); version = reader.GetInt32(1); runtime.Journey = reader.GetString(2);
                if (action != "SyncBooking" && reader.GetDateTime(4) <= DateTime.UtcNow)
                    throw new FlightWorkflowException(409, "Search session expired. Run a fresh search.");
                var allowed = JArray.Parse(reader.GetString(3)).Values<string>().ToHashSet(StringComparer.Ordinal);
                foreach (var field in new[] { "ResultIndex", "OnwardResultIndex", "ReturnResultIndex" })
                    if (Read(body, field) is { Length: > 0 } selected && !IsOwnedSelection(allowed, selected, runtime.Journey))
                        throw new FlightWorkflowException(409, "Selected result does not belong to this search session.");
            }
            else if (action is "BookFlight" or "BookFlightRoundTrip" or "BookFlightMultiCity" or "ConfirmTicket" or "SyncBooking")
                throw new FlightWorkflowException(400, "TraceId or an owned booking reference is required.");

            await store.LoadProfileAsync(runtime, profileId, hasExistingBooking ? null : version, http.RequestAborted);
            runtime.TraceId = trace;
            if (action == "SearchFlightsAsync") runtime.Journey = JourneyName(body);
            runtime.Authentication = await tokens.GetAsync(runtime, http.RequestAborted);
            await store.EventAsync(runtime, http.TraceIdentifier, action, "Started", body?.ToString(Formatting.None));
            if (body != null)
            {
                Set(body, "TokenId", runtime.Authentication.TokenId);
                if (action is "Logout" or "GetAgencyBalance")
                {
                    Set(body, "TokenAgencyId", runtime.Authentication.Member.AgencyId.ToString());
                    Set(body, "TokenMemberId", runtime.Authentication.Member.MemberId.ToString());
                }
                // Use the configured whitelisted egress identity, not an arbitrary caller value.
                Set(body, "EndUserIp", runtime.Options.EndUserIp);
                var original = http.Request.Body;
                await using var replacement = new MemoryStream(Encoding.UTF8.GetBytes(body.ToString(Formatting.None)));
                http.Request.Body = replacement; http.Request.ContentLength = replacement.Length;
                try
                {
                    await next();
                    await store.EventAsync(runtime, http.TraceIdentifier, action, "Completed",
                        JsonConvert.SerializeObject(new { HttpStatus = http.Response.StatusCode, TraceId = runtime.TraceId }));
                }
                finally { http.Request.Body = original; }
            }
            else
            {
                await next();
                await store.EventAsync(runtime, http.TraceIdentifier, action, "Completed",
                    JsonConvert.SerializeObject(new { HttpStatus = http.Response.StatusCode }));
            }
        }
        catch (FlightWorkflowException ex)
        { context.Result = new ObjectResult(ex.ToResponse(correlationId: http.TraceIdentifier)) { StatusCode = ex.StatusCode }; }
        catch (JsonException)
        { context.Result = new BadRequestObjectResult(new { Status = "Failed", Message = "Invalid flight JSON request." }); }
        catch (Exception ex)
        {
            logger.LogError(ex, "Flight workflow unavailable. CorrelationId={CorrelationId}", http.TraceIdentifier);
            if (http.Response.HasStarted) return;
            context.Result = new ObjectResult(new { Status = "Unavailable", Message = "Flight workflow storage or supplier authentication is unavailable. No automatic booking retry is allowed.", CorrelationId = http.TraceIdentifier }) { StatusCode = 503 };
        }
    }

    private static string? Read(JObject? body, string name) => body?.GetValue(name, StringComparison.OrdinalIgnoreCase)?.ToString() is { Length: > 0 } text ? text : null;
    internal static bool IsOwnedSelection(HashSet<string> allowed, string selected, string journey)
    {
        if (allowed.Contains(selected)) return true;
        if (journey != "SpecialReturn") return false;
        var parts = selected.Split(',');
        return parts.Length == 2 && parts[0] != parts[1] && parts.All(allowed.Contains);
    }

    private static void Set(JObject body, string name, object? value)
    {
        var property = body.Properties().FirstOrDefault(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        if (property != null) property.Remove();
        body[name] = value == null ? JValue.CreateNull() : JToken.FromObject(value);
    }
    private static string JourneyName(JObject? body) => Read(body, "IsSpecialReturn")?.Equals("True", StringComparison.OrdinalIgnoreCase) == true
        ? "SpecialReturn" : Read(body, "JourneyType") switch
        { "1" or "OneWay" => "OneWay", "2" or "Return" => "RoundTrip", "3" or "MultiCity" => "MultiCity", "5" or "SpecialReturn" => "SpecialReturn", _ => "Unknown" };
}
