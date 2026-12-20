using FlightWeberviceTbo;
using Newtonsoft.Json;
using static CommonTbo.generaltbo;

namespace WebApi.Services;

public sealed class FlightTokenProvider(FlightWorkflowStore store, IHttpClientFactory clients, IConfiguration configuration)
{
    public async Task<AuthObject> GetAsync(FlightRuntime runtime, CancellationToken ct = default)
    {
        await using var connection = await store.OpenAsync(ct);
        // Session-owned SQL lock works across processes and releases on connection disposal.
        await using var acquire = FlightWorkflowStore.Command(connection, """
            DECLARE @result int;
            EXEC @result=sys.sp_getapplock @Resource=@resource,@LockMode='Exclusive',@LockOwner='Session',@LockTimeout=60000;
            IF @result < 0 THROW 51002, 'Flight token refresh is busy.', 1;
            """, ("@resource", $"FlightToken:{runtime.ProfileId}:{runtime.ProfileVersion}"));
        await acquire.ExecuteNonQueryAsync(ct);
        try
        {
        await using (var select = FlightWorkflowStore.Command(connection, """
            SELECT AuthenticationProtected FROM dbo.FlightSupplierTokens
            WHERE ProfileId=@id AND ProfileVersion=@version AND ExpiresUtc>SYSUTCDATETIME() AND InvalidatedUtc IS NULL
            """, ("@id", runtime.ProfileId), ("@version", runtime.ProfileVersion)))
        {
            if (await select.ExecuteScalarAsync(ct) is string protectedJson)
            {
                try
                {
                    var authObj = JsonConvert.DeserializeObject<AuthObject>(store.Unprotect(protectedJson));
                    if (authObj != null) return authObj;
                }
                catch (System.Security.Cryptography.CryptographicException)
                {
                    // Stored token was protected with a different key ring; re-authenticate below
                }
                catch (Exception)
                {
                    // Unprotect or parse failure; re-authenticate below
                }
            }
        }
        var authenticationStartedUtc = DateTime.UtcNow;
        var client = new FlightSearchTbo(clients.CreateClient("TboFlight"), runtime.Options);
        var auth = await client.AuthenticateAsync(ct);
        if (auth?.Status != 1 || string.IsNullOrWhiteSpace(auth.TokenId) || auth.Member == null || auth.Error?.ErrorCode > 0)
            throw new FlightWorkflowException(502, "Flight supplier authentication failed. Check the configured profile, credentials and whitelisted IP.");
        var timezoneId = configuration["Tbo:Flight:TokenTimeZone"] ?? "India Standard Time";
        var expires = DailyExpiry(authenticationStartedUtc, timezoneId);
        if (expires <= DateTime.UtcNow)
            throw new FlightWorkflowException(503, "Supplier authentication crossed the daily token cutoff. Retry session initialization.");
        // Do not store transport/raw authentication response; only the fields needed by subsequent calls.
        auth.RawResponseJson = null;
        await using var save = FlightWorkflowStore.Command(connection, """
            DELETE dbo.FlightSupplierTokens WHERE ProfileId=@id AND ProfileVersion=@version;
            INSERT dbo.FlightSupplierTokens(ProfileId,ProfileVersion,AuthenticationProtected,ExpiresUtc)
            VALUES(@id,@version,@auth,@expires)
            """, ("@id", runtime.ProfileId), ("@version", runtime.ProfileVersion),
            ("@auth", store.Protect(JsonConvert.SerializeObject(auth))), ("@expires", expires));
        await save.ExecuteNonQueryAsync(ct);
        return auth;
        }
        finally
        {
            if (connection.State == System.Data.ConnectionState.Open)
            {
                await using var release = FlightWorkflowStore.Command(connection,
                    "EXEC sys.sp_releaseapplock @Resource=@resource,@LockOwner='Session'",
                    ("@resource", $"FlightToken:{runtime.ProfileId}:{runtime.ProfileVersion}"));
                await release.ExecuteNonQueryAsync(CancellationToken.None);
            }
        }
    }

    public static DateTime DailyExpiry(DateTime issuedUtc, string timezoneId)
    {
        var timezone = TimeZoneInfo.FindSystemTimeZoneById(timezoneId);
        var tomorrow = TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(issuedUtc, DateTimeKind.Utc), timezone).Date.AddDays(1);
        return TimeZoneInfo.ConvertTimeToUtc(tomorrow, timezone);
    }

    public async Task InvalidateAsync(FlightRuntime runtime)
    {
        await using var connection = await store.OpenAsync();
        await using var command = FlightWorkflowStore.Command(connection,
            "UPDATE dbo.FlightSupplierTokens SET InvalidatedUtc=SYSUTCDATETIME() WHERE ProfileId=@id AND ProfileVersion=@version",
            ("@id", runtime.ProfileId), ("@version", runtime.ProfileVersion));
        await command.ExecuteNonQueryAsync();
    }
}
