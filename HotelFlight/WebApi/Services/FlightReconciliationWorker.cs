using FlightWeberviceTbo;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace WebApi.Services;

/// <summary>Looks up uncertain bookings; never replays Book or Ticket.</summary>
public sealed class FlightReconciliationWorker(FlightWorkflowStore store, FlightTokenProvider tokens,
    IHttpClientFactory clients, IConfiguration configuration, IServiceScopeFactory scopes, ILogger<FlightReconciliationWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(30));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try { await ReconcileOneAsync(stoppingToken); }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { break; }
            catch (Exception ex) { logger.LogError(ex, "Flight reconciliation storage or supplier lookup failed. Pending attempts are retained."); }
        }
    }

    private async Task ReconcileOneAsync(CancellationToken ct)
    {
        await using var connection = await store.OpenAsync(ct);
        await using var claim = FlightWorkflowStore.Command(connection, """
            ;WITH candidate AS (
              SELECT TOP(1) a.* FROM dbo.FlightSupplierAttempts a WITH(UPDLOCK,READPAST,ROWLOCK)
              JOIN dbo.FlightSupplierProfiles p ON p.Id=a.ProfileId
              WHERE a.State IN(N'Unknown',N'InProgress',N'PendingVerification',N'Held')
                AND p.IsEnabled=1 AND p.Environment=@environment
                AND a.NextCheckUtc<=SYSUTCDATETIME() AND (a.LeaseUntilUtc IS NULL OR a.LeaseUntilUtc<SYSUTCDATETIME())
              ORDER BY a.NextCheckUtc,a.Id
            )
            UPDATE candidate SET LeaseUntilUtc=DATEADD(MINUTE,3,SYSUTCDATETIME()),CheckCount=CheckCount+1
            OUTPUT INSERTED.Id,INSERTED.ProfileId,INSERTED.ProfileVersion,INSERTED.OwnerId,INSERTED.JourneyType,
              INSERTED.TraceId,INSERTED.PNR,INSERTED.SupplierBookingId,INSERTED.RequestProtected,INSERTED.CheckCount,INSERTED.Stage,INSERTED.ExpectedItineraryJson;
            """, ("@environment", configuration["Tbo:Flight:Environment"] ?? "Test"));
        long id; int profile, version, count; string owner, journey, requestJson, stage; string? trace, pnr, booking, expected;
        await using (var reader = await claim.ExecuteReaderAsync(ct))
        {
            if (!await reader.ReadAsync(ct)) return;
            id = reader.GetInt64(0); profile = reader.GetInt32(1); version = reader.GetInt32(2);
            owner = reader.GetString(3); journey = reader.GetString(4);
            trace = reader.IsDBNull(5) ? null : reader.GetString(5); pnr = reader.IsDBNull(6) ? null : reader.GetString(6);
            booking = reader.IsDBNull(7) ? null : reader.GetInt32(7).ToString();
            requestJson = store.Unprotect(reader.GetString(8)); count = reader.GetInt32(9); stage = reader.GetString(10);
            expected = reader.IsDBNull(11) ? null : reader.GetString(11);
        }
        var runtime = new FlightRuntime { Owner = owner, Journey = journey };
        await store.LoadProfileAsync(runtime, profile, version, ct);
        var auth = await tokens.GetAsync(runtime, ct);
        var request = JObject.Parse(requestJson);
        var lead = (request["Passengers"] as JArray)?.FirstOrDefault(p => p["IsLeadPax"]?.Value<bool>() == true)
            ?? (request["Passengers"] as JArray)?.FirstOrDefault();
        var supplier = new FlightSearchTbo(clients.CreateClient("TboFlight"), runtime.Options);
        var result = await supplier.GetBookingDetailsAsync(auth.TokenId, booking, pnr, trace,
            lead?["FirstName"]?.ToString(), lead?["LastName"]?.ToString());
        var data = result?.Response?.ToBookingResult();
        // A shared domestic-return TraceId may resolve the other leg. Never attach
        // that PNR to this attempt without verifying the complete selected itinerary.
        if (data?.FlightItinerary != null &&
            ((!string.IsNullOrWhiteSpace(expected) && expected != FlightItineraryIdentity.FromBooking(data)) ||
             (pnr != null && pnr != data.PNR) || (booking != null && booking != data.BookingId.ToString())))
        {
            await store.CompleteAttemptAsync(id, "NeedsReview", null, null, null);
            await store.EventAsync(runtime, $"reconcile-{id}", "GetBookingDetails", "IdentityMismatch",
                JsonConvert.SerializeObject(new { AttemptId = id, Reason = "Lookup did not match the expected itinerary/booking reference." }), id);
            return;
        }
        var state = result?.Response?.ResponseStatus == 1 && result.Response.Error?.ErrorCode is null or 0
            ? FlightTicketState.Resolve(data) : "Unknown";
        if (stage == "Ticket" && state == "Held") state = "PendingVerification";
        if (result?.Response?.Error?.ErrorCode == 6) await tokens.InvalidateAsync(runtime);
        if (count >= 10 && state is "Unknown" or "PendingVerification") state = "NeedsReview";
        await store.CompleteAttemptAsync(id, state, data?.PNR, data?.BookingId > 0 ? data.BookingId : null,
            result?.RawResponseJson ?? JsonConvert.SerializeObject(result));
        await using var release = FlightWorkflowStore.Command(connection, """
            UPDATE dbo.FlightSupplierAttempts SET LeaseUntilUtc=NULL,
              NextCheckUtc=DATEADD(SECOND,@delay,SYSUTCDATETIME()),LastTicketDate=@deadline WHERE Id=@id;
            """, ("@delay", state == "Held" ? 900 : Math.Min(1800, 30 * count)),
            ("@deadline", data?.FlightItinerary?.LastTicketDate), ("@id", id));
        await release.ExecuteNonQueryAsync(ct);
        await store.EventAsync(runtime, $"reconcile-{id}", "GetBookingDetails", state,
            JsonConvert.SerializeObject(new { AttemptId = id, data?.PNR, data?.BookingId, State = state, CheckCount = count }), id);
        if (data?.FlightItinerary != null && !string.IsNullOrWhiteSpace(data.PNR) && data.BookingId > 0)
        {
            try
            {
                using var scope = scopes.CreateScope();
                var scopedRuntime = scope.ServiceProvider.GetRequiredService<FlightRuntime>();
                scopedRuntime.ProfileId = runtime.ProfileId; scopedRuntime.ProfileVersion = runtime.ProfileVersion;
                scopedRuntime.Owner = runtime.Owner; scopedRuntime.Environment = runtime.Environment;
                var repository = scope.ServiceProvider.GetRequiredService<WebApi.DAL.FlightAPI.IBookingRepository>();
                var projection = FlightBookingProjection.FromSupplier(data);
                await repository.SaveBookingAsync(new WebApi.Models.TboRootObject
                {
                    Response = new WebApi.Models.TboMainResponse { ResponseStatus = 1, Response = projection }
                }, JsonConvert.SerializeObject(projection), ct);
                await repository.UpdateBookingWithTicketAsync(projection, JsonConvert.SerializeObject(data), ct);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Flight booking projection repair failed. AttemptId={AttemptId}", id);
                await store.CompleteAttemptAsync(id, "NeedsReview", data.PNR, data.BookingId, null);
                await store.EventAsync(runtime, $"reconcile-{id}", "DatabaseSave", "NeedsReview",
                    JsonConvert.SerializeObject(new { AttemptId = id, Reason = "Legacy booking projection repair failed; protected supplier details are retained." }), id);
            }
        }
    }
}
