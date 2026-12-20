using System.Security.Cryptography;
using System.Text;
using FlightWeberviceTbo;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace WebApi.Services;

public sealed class FlightRuntime
{
    public TboFlightOptions Options { get; set; } = new();
    public int ProfileId { get; set; }
    public int ProfileVersion { get; set; }
    public string Environment { get; set; } = "Test";
    public string Owner { get; set; } = "";
    public bool IsAdmin { get; set; }
    public string Journey { get; set; } = "Unknown";
    public string? TraceId { get; set; }
    public string? RequestKey { get; set; }
    public JObject? Request { get; set; }
    public CommonTbo.generaltbo.AuthObject? Authentication { get; set; }
    public Dictionary<string, string> QuotedItineraries { get; } = new(StringComparer.Ordinal);
    public string? VerifiedFareRules { get; set; }
}

public sealed class FlightWorkflowException(int statusCode, string message) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
    public FlightAttemptConflict? ExistingAttempt { get; init; }
    public object ToResponse(string? traceId = null, string? correlationId = null) => new
    {
        Status = "Blocked", Message, TraceId = traceId, CorrelationId = correlationId,
        ExistingAttempt, Retryable = false,
        Action = ExistingAttempt == null ? null : "RetrieveExistingAttempt"
    };
}

public sealed record FlightAttemptConflict(long AttemptId, string ConflictType, string State,
    string? TraceId, string? PNR, int? BookingId, string Stage)
{
    public string StatusUrl => $"/api/FlightOperations/attempts/{AttemptId}";
}

public static class FlightPrivacy
{
    private static readonly HashSet<string> Sensitive = new(StringComparer.OrdinalIgnoreCase)
    { "TokenId", "Password", "PasswordProtected", "PassportNo", "PassportNumber", "PAN", "DateOfBirth",
      "Email", "ContactNo", "Phone", "AddressLine1", "AddressLine2", "GSTNumber", "GSTCompanyEmail",
      "GSTCompanyContactNumber", "FirstName", "LastName", "MiddleName", "PassportExpiry", "PassportIssueDate" };

    public static string Hash(string value) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));

    public static string? Redact(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return null;
        try
        {
            var token = JToken.Parse(json);
            foreach (var property in Descendants(token).OfType<JProperty>().ToList())
                if (Sensitive.Contains(property.Name)) property.Value = "[REDACTED]";
            return token.ToString(Formatting.None);
        }
        catch (JsonException) { return "[Unstructured payload omitted]"; }
    }

    private static IEnumerable<JToken> Descendants(JToken token)
    {
        yield return token;
        if (token is JContainer container)
            foreach (var child in container.Children())
                foreach (var descendant in Descendants(child)) yield return descendant;
    }
}

public sealed class FlightWorkflowStore(IConfiguration configuration, IDataProtectionProvider protection)
{
    private readonly IDataProtector _protector = protection.CreateProtector("FlightWorkflow.v1");
    public string Protect(string value) => _protector.Protect(value);
    public string Unprotect(string value) => _protector.Unprotect(value);
    public SqlConnection Connection() => new(configuration.GetConnectionString("ConnStr")
        ?? throw new InvalidOperationException("ConnStr is required."));

    public async Task<SqlConnection> OpenAsync(CancellationToken ct = default)
    {
        var connection = Connection();
        try { await connection.OpenAsync(ct); return connection; }
        catch { await connection.DisposeAsync(); throw; }
    }

    public static SqlCommand Command(SqlConnection connection, string sql, params (string Key, object? Value)[] values)
    {
        var command = new SqlCommand(sql, connection);
        foreach (var (key, value) in values) command.Parameters.AddWithValue(key, value ?? DBNull.Value);
        return command;
    }

    public async Task LoadProfileAsync(FlightRuntime runtime, int? pinnedId = null, int? pinnedVersion = null, CancellationToken ct = default)
    {
        var configuredEnv = configuration["Tbo:Flight:Environment"];
        await using var connection = await OpenAsync(ct);
        await using var command = Command(connection, """
            SELECT TOP 1 Id, Version, Environment, OptionsJson, PasswordProtected, PasswordSecretName
            FROM dbo.FlightSupplierProfiles
            WHERE (@id IS NOT NULL AND Id=@id AND (@version IS NULL OR Version=@version))
               OR (@id IS NULL AND IsEnabled=1 AND (@environment IS NULL OR Environment=@environment))
            ORDER BY Id ASC
            """, ("@environment", string.IsNullOrWhiteSpace(configuredEnv) ? (object)DBNull.Value : configuredEnv), ("@id", pinnedId), ("@version", pinnedVersion));
        await using var reader = await command.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct)) throw new FlightWorkflowException(409, "Flight profile unavailable or changed. Start a fresh search; existing bookings require their original environment/profile.");
        runtime.ProfileId = reader.GetInt32(0); runtime.ProfileVersion = reader.GetInt32(1);
        runtime.Environment = reader.GetString(2);
        runtime.Options = JsonConvert.DeserializeObject<TboFlightOptions>(reader.GetString(3)) ?? new();
        // An empty encrypted field is equivalent to an unpopulated profile field.
        // Do not try to decrypt it: let the environment-specific configuration fallback apply.
        var protectedPassword = reader.IsDBNull(4) ? null : reader.GetString(4);
        var passwordSecretName = reader.IsDBNull(5) ? null : reader.GetString(5);
        string? decryptedPassword = null;
        if (!string.IsNullOrWhiteSpace(protectedPassword))
        {
            try { decryptedPassword = Unprotect(protectedPassword); }
            catch (System.Security.Cryptography.CryptographicException) { decryptedPassword = null; }
            catch (Exception) { decryptedPassword = null; }
        }
        runtime.Options.Password = !string.IsNullOrWhiteSpace(decryptedPassword)
            ? decryptedPassword
            : (!string.IsNullOrWhiteSpace(passwordSecretName)
                ? configuration[passwordSecretName] ?? runtime.Options.Password ?? ""
                : runtime.Options.Password ?? "");

        runtime.Options = ApplyConfigurationFallbacks(runtime.Options, runtime.Environment, configuration);
        ValidateProfile(runtime.Options, runtime.Environment);

    }

    public static TboFlightOptions ApplyConfigurationFallbacks(
        TboFlightOptions options, string environment, IConfiguration configuration)
    {
        string? FirstConfigured(params string[] keys) => keys
            .Select(key => configuration[key])
            .FirstOrDefault(value => !string.IsNullOrWhiteSpace(value));

        if (string.IsNullOrWhiteSpace(options.ClientId))
            options.ClientId = FirstConfigured("Tbo:Flight:ClientId", "Tbo:Credentials:ClientId") ?? "";
        if (string.IsNullOrWhiteSpace(options.UserName))
            options.UserName = FirstConfigured("Tbo:Flight:UserName", "Tbo:Credentials:UserName") ?? "";
        if (string.IsNullOrWhiteSpace(options.EndUserIp))
            options.EndUserIp = FirstConfigured("Tbo:Flight:EndUserIp", "Tbo:Credentials:EndUserIp") ?? "";
        if (string.IsNullOrWhiteSpace(options.Password))
        {
            var environmentPasswordKey = string.Equals(environment, "Live", StringComparison.OrdinalIgnoreCase)
                ? "Tbo:Credentials:Password"
                : "Tbo:Credentials:TestPassword";
            var environmentSecretKey = string.Equals(environment, "Live", StringComparison.OrdinalIgnoreCase)
                ? "Tbo:FlightSecrets:LivePassword"
                : "Tbo:FlightSecrets:TestPassword";
            options.Password = FirstConfigured("Tbo:Flight:Password", environmentPasswordKey, environmentSecretKey) ?? "";
        }
        if (string.IsNullOrWhiteSpace(options.AuthenticateUrl))
            options.AuthenticateUrl = configuration["Tbo:Flight:AuthenticateUrl"] ?? "https://sharedapi.tektravels.com/SharedData.svc/rest/Authenticate";
        if (string.IsNullOrWhiteSpace(options.BaseUrl))
            options.BaseUrl = configuration["Tbo:Flight:BaseUrl"] ?? "http://api.tektravels.com/BookingEngineService_Air/AirService.svc/rest/";
        return options;
    }

    public static void ValidateProfile(TboFlightOptions options, string environment)
    {
        if (string.IsNullOrWhiteSpace(options.ClientId) || string.IsNullOrWhiteSpace(options.UserName) ||
            string.IsNullOrWhiteSpace(options.Password) || string.IsNullOrWhiteSpace(options.EndUserIp))
            throw new FlightWorkflowException(503, "Flight supplier credentials are incomplete.");
        var expectedHosts = environment == "Live"
            ? new[] { "api.travelboutiqueonline.com", "tboapi.travelboutiqueonline.com", "booking.travelboutiqueonline.com", "sharedapi.travelboutiqueonline.com" }
            : new[] { "api.tektravels.com", "sharedapi.tektravels.com", "apitest.tektravels.com" };
        foreach (var property in typeof(TboFlightOptions).GetProperties().Where(p => p.Name.EndsWith("Url")))
        {
            var value = property.GetValue(options) as string;
            if (string.IsNullOrWhiteSpace(value)) continue;
            if (!Uri.TryCreate(value, UriKind.Absolute, out var uri) || !expectedHosts.Contains(uri.Host, StringComparer.OrdinalIgnoreCase) ||
                !string.IsNullOrEmpty(uri.UserInfo) || !uri.IsDefaultPort ||
                (uri.Scheme != "https" && !(environment == "Test" && uri.Scheme == "http")))
                throw new FlightWorkflowException(503, $"Invalid {environment} endpoint profile: {property.Name}.");
        }
        if (string.IsNullOrWhiteSpace(options.AuthenticateUrl) || string.IsNullOrWhiteSpace(options.BaseUrl))
            throw new FlightWorkflowException(503, "AuthenticateUrl and flight BaseUrl are required.");
        var flightBase = new Uri(options.BaseUrl.TrimEnd('/') + "/");
        var bookingBase = new Uri("https://booking.travelboutiqueonline.com/AirAPI_V10/AirService.svc/rest/");
        foreach (var property in typeof(TboFlightOptions).GetProperties().Where(p => p.Name.EndsWith("Url") &&
                     p.Name is not ("BaseUrl" or "AuthenticateUrl" or "LogoutUrl" or "GetAgencyBalanceUrl")))
        {
            var endpoint = property.GetValue(options) as string;
            if (string.IsNullOrWhiteSpace(endpoint)) continue;
            var epUri = new Uri(endpoint);
            var isLiveBookingEndpoint = environment == "Live" && property.Name is ("BookUrl" or "TicketUrl" or "GetBookingDetailsUrl" or "SendChangeRequestUrl" or "GetChangeRequestStatusUrl" or "GetCancellationChargesUrl" or "ReleasePnrUrl");
            var targetBase = isLiveBookingEndpoint ? bookingBase : flightBase;
            if (!targetBase.IsBaseOf(epUri) && !flightBase.IsBaseOf(epUri))
                throw new FlightWorkflowException(503, $"Flight endpoint {property.Name} must use the configured flight BaseUrl service family.");
        }
    }

    public async Task SaveSearchAsync(FlightRuntime runtime, string traceId, string resultsJson, CancellationToken ct = default)
    {
        var minutes = Math.Clamp(configuration.GetValue<int?>("Tbo:Flight:SearchSessionMinutes") ?? 15, 1, 60);
        await using var connection = await OpenAsync(ct);
        await using var command = Command(connection, """
            INSERT dbo.FlightSearchSessions(TraceId,OwnerId,ProfileId,ProfileVersion,JourneyType,SelectionJson,ExpiresUtc)
            VALUES(@trace,@owner,@profile,@version,@journey,@results,DATEADD(MINUTE,@minutes,SYSUTCDATETIME()))
            """, ("@trace", traceId), ("@owner", runtime.Owner), ("@profile", runtime.ProfileId),
            ("@version", runtime.ProfileVersion), ("@journey", runtime.Journey), ("@results", resultsJson), ("@minutes", minutes));
        await command.ExecuteNonQueryAsync(ct);
    }

    public async Task<long> BeginAttemptAsync(FlightRuntime runtime, string stage, string? traceId, string? resultIndex, string? leg, string? requestJson)
    {
        var identity = AttemptIdentity(runtime, stage, traceId, resultIndex, requestJson);
        var request = string.IsNullOrWhiteSpace(requestJson) ? runtime.Request : JObject.Parse(requestJson);
        if (request != null && runtime.VerifiedFareRules != null) request["VerifiedFareRules"] = JToken.Parse(runtime.VerifiedFareRules);
        var keyHash = string.IsNullOrWhiteSpace(runtime.RequestKey) ? null
            : FlightPrivacy.Hash($"{runtime.Owner}|{runtime.ProfileId}|{stage}|{leg}|{runtime.RequestKey}");
        var expected = resultIndex != null && runtime.QuotedItineraries.TryGetValue(resultIndex, out var itinerary) ? itinerary : null;
        await using var connection = await OpenAsync();
        await using var command = Command(connection, """
            SET XACT_ABORT ON; BEGIN TRANSACTION;
            IF NOT EXISTS(SELECT 1 FROM dbo.FlightSupplierProfiles WITH(UPDLOCK,HOLDLOCK)
              WHERE Id=@profile AND Version=@version AND IsEnabled=1)
            BEGIN ROLLBACK; THROW 51005,'Supplier profile changed during checkout. Run a fresh search.',1; END;
            DECLARE @id bigint, @state nvarchar(30), @pnr nvarchar(50), @bookingId int, @createdUtc datetime2;
            SELECT @id=Id, @state=State, @pnr=PNR, @bookingId=SupplierBookingId, @createdUtc=CreatedUtc
            FROM dbo.FlightSupplierAttempts WITH(UPDLOCK,HOLDLOCK) WHERE IdentityHash=@hash;
            IF @id IS NOT NULL AND @state = N'NeedsReview' AND @pnr IS NULL AND @bookingId IS NULL AND @createdUtc < DATEADD(MINUTE, -15, SYSUTCDATETIME())
            BEGIN
              SET @state = N'Rejected';
              UPDATE dbo.FlightSupplierAttempts SET State=N'Rejected', UpdatedUtc=SYSUTCDATETIME() WHERE Id=@id;
            END;
            IF @id IS NOT NULL AND @state <> N'Rejected'
            BEGIN ROLLBACK; THROW 51001, 'Booking attempt already exists. Retrieve its status; do not repeat the supplier mutation.', 1; END;
            IF @id IS NULL
            BEGIN
              INSERT dbo.FlightSupplierAttempts(IdentityHash,OwnerId,ProfileId,ProfileVersion,JourneyType,Stage,Leg,TraceId,ResultIndex,RequestProtected,RequestKey,RequestKeyHash,ExpectedItineraryJson,State)
              VALUES(@hash,@owner,@profile,@version,@journey,@stage,@leg,@trace,@index,@request,@key,@keyHash,@expected,N'InProgress');
              SET @id=SCOPE_IDENTITY();
            END
            ELSE UPDATE dbo.FlightSupplierAttempts SET State=N'InProgress',RequestProtected=@request,UpdatedUtc=SYSUTCDATETIME(),
              NextCheckUtc=DATEADD(MINUTE,6,SYSUTCDATETIME()),CheckCount=0 WHERE Id=@id;
            COMMIT; SELECT @id;
            """, ("@hash", identity), ("@owner", runtime.Owner), ("@profile", runtime.ProfileId),
            ("@version", runtime.ProfileVersion), ("@journey", runtime.Journey), ("@stage", stage), ("@leg", leg),
            ("@trace", traceId), ("@index", resultIndex), ("@request", Protect(request?.ToString(Formatting.None) ?? "{}")),
            ("@key", runtime.RequestKey), ("@keyHash", keyHash), ("@expected", expected));
        try { return Convert.ToInt64(await command.ExecuteScalarAsync()); }
        catch (SqlException ex) when (ex.Number == 51005)
        { throw new FlightWorkflowException(409, "Supplier profile changed during checkout. Run a fresh search."); }
        catch (SqlException ex) when (ex.Number is 51001 or 2601 or 2627)
        {
            // A new search trace does not locate the earlier attempt. Return its
            // owner-scoped reference without exposing protected requests or tokens.
            await using var lookupConnection = await OpenAsync();
            await using var lookup = Command(lookupConnection, """
                SELECT TOP(1) Id,State,TraceId,PNR,SupplierBookingId,Stage,
                    CASE WHEN IdentityHash=@identity THEN N'SamePassengerItinerary' ELSE N'IdempotencyKeyReused' END
                FROM dbo.FlightSupplierAttempts
                WHERE OwnerId=@owner AND ProfileId=@profile
                  AND (IdentityHash=@identity OR (@key IS NOT NULL AND RequestKeyHash=@key))
                ORDER BY CASE WHEN IdentityHash=@identity THEN 0 ELSE 1 END,Id DESC
                """, ("@owner", runtime.Owner), ("@profile", runtime.ProfileId), ("@identity", identity), ("@key", keyHash));
            await using var reader = await lookup.ExecuteReaderAsync();
            FlightAttemptConflict? existing = await reader.ReadAsync()
                ? new(reader.GetInt64(0), reader.GetString(6), reader.GetString(1),
                    reader.IsDBNull(2) ? null : reader.GetString(2), reader.IsDBNull(3) ? null : reader.GetString(3),
                    reader.IsDBNull(4) ? null : reader.GetInt32(4), reader.GetString(5)) : null;
            throw new FlightWorkflowException(409, existing == null
                ? "Booking/idempotency reference already exists. Retrieve the attempt status before retrying."
                : $"Existing attempt #{existing.AttemptId} is {existing.State}. Retrieve that attempt before submitting another booking.")
                { ExistingAttempt = existing };
        }
    }

    public async Task RegisterQuotedResultAsync(FlightRuntime runtime, string traceId, string resultIndex)
    {
        await using var connection = await OpenAsync();
        await using var command = Command(connection, """
            UPDATE dbo.FlightSearchSessions SET SelectionJson=JSON_MODIFY(SelectionJson,'append $',@index)
            WHERE TraceId=@trace AND OwnerId=@owner AND ProfileId=@profile
              AND NOT EXISTS(SELECT 1 FROM OPENJSON(SelectionJson) WHERE value=@index)
            """, ("@index", resultIndex), ("@trace", traceId), ("@owner", runtime.Owner), ("@profile", runtime.ProfileId));
        await command.ExecuteNonQueryAsync();
    }

    public static string AttemptIdentity(FlightRuntime runtime, string stage, string? traceId, string? resultIndex, string? requestJson)
    {
        var request = string.IsNullOrWhiteSpace(requestJson) ? runtime.Request : JObject.Parse(requestJson);
        // Stable identity excludes refreshed prices, consent flags, SSR and tokens. They must not create a second PNR.
        var passengers = request?.GetValue("Passengers", StringComparison.OrdinalIgnoreCase) as JArray;
        var names = passengers != null
            ? string.Join("|", passengers.Select(p => $"{p["FirstName"]?.ToString().Trim()}:{p["LastName"]?.ToString().Trim()}:{p["PaxType"]}".ToUpperInvariant()).OrderBy(x => x, StringComparer.Ordinal)) : "";
        var isHeldTicket = stage == "Ticket" && !string.IsNullOrWhiteSpace(request?["BookingId"]?.ToString());
        var reference = isHeldTicket
            ? $"{request["BookingId"]}:{request["PNR"]}" : resultIndex;
        var itinerary = !isHeldTicket && resultIndex != null && runtime.QuotedItineraries.TryGetValue(resultIndex, out var quoted) ? quoted : $"{traceId}|{reference}";
        if (isHeldTicket) names = "";
        return FlightPrivacy.Hash($"{runtime.ProfileId}|{runtime.ProfileVersion}|{runtime.Owner}|{stage}|{itinerary}|{names}");
    }

    public async Task<CommonTbo.generaltbo.ReturnMessageDataset?> CachedAttemptAsync(FlightRuntime runtime, string stage, string? traceId, string? index, string? requestJson)
    {
        await using var connection = await OpenAsync();
        await using var command = Command(connection, """
            SELECT MutationResultProtected FROM dbo.FlightSupplierAttempts WHERE IdentityHash=@hash
              AND State IN(N'Held',N'PendingVerification',N'Ticketed')
            """, ("@hash", AttemptIdentity(runtime, stage, traceId, index, requestJson)));
        var value = await command.ExecuteScalarAsync();
        return value is string snapshot ? JsonConvert.DeserializeObject<CommonTbo.generaltbo.ReturnMessageDataset>(Unprotect(snapshot)) : null;
    }

    public async Task CompleteAttemptAsync(long id, string state, string? pnr, int? bookingId, string? response, string? mutationResult = null)
    {
        await using var connection = await OpenAsync();
        await using var command = Command(connection, """
            UPDATE dbo.FlightSupplierAttempts SET State=@state,PNR=COALESCE(@pnr,PNR),SupplierBookingId=COALESCE(@booking, SupplierBookingId),
              ResponseProtected=COALESCE(@response,ResponseProtected),MutationResultProtected=COALESCE(@mutation,MutationResultProtected),UpdatedUtc=SYSUTCDATETIME(),
              NextCheckUtc=DATEADD(SECOND,30,SYSUTCDATETIME()) WHERE Id=@id
            """, ("@id", id), ("@state", state), ("@pnr", string.IsNullOrWhiteSpace(pnr) ? null : pnr), ("@booking", bookingId),
            ("@response", response == null ? null : Protect(response)), ("@mutation", mutationResult == null ? null : Protect(mutationResult)));
        await command.ExecuteNonQueryAsync();
    }

    public async Task EventAsync(FlightRuntime runtime, string correlation, string stage, string status, string? details, long? attemptId = null)
    {
        await using var connection = await OpenAsync();
        await using var command = Command(connection, """
            INSERT dbo.FlightWorkflowEvents(AttemptId,OwnerId,ProfileId,JourneyType,CorrelationId,Stage,Status,DetailsJson)
            VALUES(@attempt,@owner,@profile,@journey,@correlation,@stage,@status,@details)
            """, ("@attempt", attemptId), ("@owner", runtime.Owner), ("@profile", runtime.ProfileId),
            ("@journey", runtime.Journey), ("@correlation", correlation), ("@stage", stage), ("@status", status), ("@details", FlightPrivacy.Redact(details)));
        await command.ExecuteNonQueryAsync();
    }

    public async Task SynchronizeVerifiedBookingAsync(FlightRuntime runtime, WebApi.Models.FlightAPI.BookingDetailResult data, string response)
    {
        await using var connection = await OpenAsync();
        await using var select = Command(connection, """
            SELECT Id,Stage,ExpectedItineraryJson FROM dbo.FlightSupplierAttempts
            WHERE OwnerId=@owner AND ProfileId=@profile AND (SupplierBookingId=@booking OR PNR=@pnr)
            """, ("@owner", runtime.Owner), ("@profile", runtime.ProfileId), ("@booking", data.BookingId), ("@pnr", data.PNR));
        var rows = new List<(long Id, string Stage, string? Itinerary)>();
        await using (var reader = await select.ExecuteReaderAsync())
            while (await reader.ReadAsync()) rows.Add((reader.GetInt64(0), reader.GetString(1), reader.IsDBNull(2) ? null : reader.GetString(2)));
        foreach (var row in rows)
        {
            if (row.Itinerary != null && row.Itinerary != FlightItineraryIdentity.FromBooking(data)) continue;
            var state = FlightTicketState.Resolve(data);
            if (row.Stage == "Ticket" && state == "Held") state = "PendingVerification";
            await CompleteAttemptAsync(row.Id, state, data.PNR, data.BookingId, response);
        }
    }
}
