using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using WebApi.Services;

namespace WebApi.Controllers.FlightAPI;

[ApiController]
[Route("api/FlightOperations")]
public sealed class FlightOperationsController(FlightRuntime runtime, FlightWorkflowStore store) : ControllerBase
{
    public sealed record Credentials(string UserName, string Password, string ClientId, string EndUserIp);

    [HttpPut("profile/{id:int}/credentials")]
    public async Task<IActionResult> SaveCredentials(int id, [FromBody] Credentials credentials)
    {
        if (!runtime.IsAdmin) return StatusCode(403);
        if (new[] { credentials.UserName, credentials.Password, credentials.ClientId, credentials.EndUserIp }.Any(string.IsNullOrWhiteSpace))
            return BadRequest(new { Message = "All credential fields are required." });
        await using var connection = await store.OpenAsync(HttpContext.RequestAborted);
        await using var command = FlightWorkflowStore.Command(connection, """
            SET XACT_ABORT ON; BEGIN TRANSACTION;
            IF EXISTS(SELECT 1 FROM dbo.FlightSupplierProfiles p WHERE p.Id=@id
              AND EXISTS(SELECT 1 FROM dbo.FlightSupplierAttempts a WHERE a.ProfileId=p.Id)
              AND (JSON_VALUE(p.OptionsJson,'$.UserName')<>@user OR JSON_VALUE(p.OptionsJson,'$.ClientId')<>@client))
            BEGIN ROLLBACK; THROW 51004,'An existing booking profile cannot be reassigned to a different supplier account.',1; END;
            IF EXISTS(SELECT 1 FROM dbo.FlightSupplierAttempts WITH(UPDLOCK,HOLDLOCK) WHERE ProfileId=@id AND State IN('Unknown','InProgress','PendingVerification','Held'))
            BEGIN ROLLBACK; THROW 51003,'Resolve active booking attempts before changing credentials.',1; END;
            UPDATE dbo.FlightSupplierProfiles SET
              OptionsJson=JSON_MODIFY(JSON_MODIFY(JSON_MODIFY(JSON_MODIFY(OptionsJson,'$.UserName',@user),'$.ClientId',@client),'$.EndUserIp',@ip),'$.Password',NULL),
              PasswordProtected=@password,PasswordSecretName=NULL,Version=Version+1,UpdatedUtc=SYSUTCDATETIME()
              WHERE Id=@id;
            DELETE dbo.FlightSupplierTokens WHERE ProfileId=@id;
            COMMIT;
            """, ("@id", id), ("@user", credentials.UserName), ("@client", credentials.ClientId), ("@ip", credentials.EndUserIp),
            ("@password", store.Protect(credentials.Password)));
        await command.ExecuteNonQueryAsync(HttpContext.RequestAborted);
        runtime.ProfileId = id; runtime.Journey = "Administration";
        await store.EventAsync(runtime, HttpContext.TraceIdentifier, "CredentialUpdate", "Success", "{}");
        return Ok(new { Message = "Encrypted supplier credentials saved. Existing search sessions must be refreshed." });
    }

    [HttpGet("attempts")]
    public async Task<IActionResult> Attempts([FromQuery] string? traceId = null)
    {
        await using var connection = await store.OpenAsync(HttpContext.RequestAborted);
        await using var command = FlightWorkflowStore.Command(connection, """
            SELECT TOP(100) Id,JourneyType,Stage,Leg,TraceId,PNR,SupplierBookingId,State,LastTicketDate,CreatedUtc,UpdatedUtc
            FROM dbo.FlightSupplierAttempts WHERE OwnerId=@owner AND (@trace IS NULL OR TraceId=@trace) ORDER BY Id DESC
            """, ("@owner", runtime.Owner), ("@trace", traceId));
        await using var reader = await command.ExecuteReaderAsync(HttpContext.RequestAborted);
        var rows = new List<Dictionary<string, object?>>();
        while (await reader.ReadAsync(HttpContext.RequestAborted))
            rows.Add(Enumerable.Range(0, reader.FieldCount).ToDictionary(reader.GetName, i => reader.IsDBNull(i) ? null : reader.GetValue(i)));
        return Ok(rows);
    }

    [HttpGet("attempts/{id:long}")]
    public async Task<IActionResult> Details(long id)
    {
        await using var connection = await store.OpenAsync(HttpContext.RequestAborted);
        await using var command = FlightWorkflowStore.Command(connection,
            "SELECT State,ResponseProtected FROM dbo.FlightSupplierAttempts WHERE Id=@id AND OwnerId=@owner",
            ("@id", id), ("@owner", runtime.Owner));
        await using var reader = await command.ExecuteReaderAsync(HttpContext.RequestAborted);
        if (!await reader.ReadAsync(HttpContext.RequestAborted)) return NotFound();
        var json = reader.IsDBNull(1) ? null : store.Unprotect(reader.GetString(1));
        return Ok(new { AttemptId = id, State = reader.GetString(0),
            SupplierResponse = json == null ? (System.Text.Json.JsonElement?)null : System.Text.Json.JsonSerializer.Deserialize<System.Text.Json.JsonElement>(json) });
    }
}
