using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json.Linq;
using WebApi.Services;

namespace WebApi.Controllers.HotelAPi;

[ApiController]
[Route("api/HotelOperations")]
public sealed class HotelOperationsController : ControllerBase
{
    private readonly IConfiguration _configuration;
    private readonly HotelProfileStore _profileStore;

    public HotelOperationsController(IConfiguration configuration, HotelProfileStore profileStore)
    {
        _configuration = configuration;
        _profileStore = profileStore;
    }

    public sealed record HotelCredentialsUpdate(
        string? AgencyUserName,
        string? AgencyPassword,
        string? StaticUserName,
        string? StaticPassword,
        string? ClientId,
        string? EndUserIp,
        string? HotelSearchUrl,
        string? HotelPreBookUrl,
        string? HotelBookUrl,
        string? AuthenticateUrl
    );

    [HttpGet("profiles")]
    public async Task<IActionResult> GetProfiles(CancellationToken ct)
    {
        var connStr = _configuration.GetConnectionString("ConnStr");
        if (string.IsNullOrWhiteSpace(connStr)) return StatusCode(500, "ConnStr not configured.");

        await using var connection = new SqlConnection(connStr);
        await connection.OpenAsync(ct);

        await using var command = new SqlCommand(@"
            SELECT Id, Environment, Version, IsEnabled, OptionsJson, UpdatedUtc
            FROM dbo.HotelSupplierProfiles
            ORDER BY Id ASC", connection);

        await using var reader = await command.ExecuteReaderAsync(ct);
        var list = new List<object>();
        while (await reader.ReadAsync(ct))
        {
            var optionsJson = reader.GetString(reader.GetOrdinal("OptionsJson"));
            JObject? parsed = null;
            try { parsed = JObject.Parse(optionsJson); } catch { }

            // Mask password for display
            if (parsed != null)
            {
                if (parsed.ContainsKey("AgencyPassword")) parsed["AgencyPassword"] = "******";
                if (parsed.ContainsKey("StaticPassword")) parsed["StaticPassword"] = "******";
            }

            list.Add(new
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                Environment = reader.GetString(reader.GetOrdinal("Environment")),
                Version = reader.GetInt32(reader.GetOrdinal("Version")),
                IsEnabled = reader.GetBoolean(reader.GetOrdinal("IsEnabled")),
                UpdatedUtc = reader.GetDateTime(reader.GetOrdinal("UpdatedUtc")),
                Options = parsed
            });
        }

        return Ok(list);
    }

    [HttpPost("switch/{environment}")]
    public async Task<IActionResult> SwitchEnvironment(string environment, CancellationToken ct)
    {
        if (!string.Equals(environment, "Live", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(environment, "Test", StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest(new { Message = "Environment must be either 'Test' or 'Live'." });
        }

        var connStr = _configuration.GetConnectionString("ConnStr");
        if (string.IsNullOrWhiteSpace(connStr)) return StatusCode(500, "ConnStr not configured.");

        await using var connection = new SqlConnection(connStr);
        await connection.OpenAsync(ct);

        await using var command = new SqlCommand(@"
            UPDATE dbo.HotelSupplierProfiles
            SET IsEnabled = CASE WHEN LOWER(Environment) = LOWER(@env) THEN 1 ELSE 0 END,
                UpdatedUtc = SYSUTCDATETIME()
            WHERE Environment IN ('Test', 'Live')", connection);

        command.Parameters.AddWithValue("@env", environment.Trim());
        var rows = await command.ExecuteNonQueryAsync(ct);

        HotelProfileStore.InvalidateCache();

        return Ok(new
        {
            Message = $"Hotel supplier profile successfully switched to {environment.ToUpperInvariant()}.",
            ActiveEnvironment = environment.ToUpperInvariant(),
            RowsAffected = rows
        });
    }

    [HttpPut("profile/{id:int}/credentials")]
    public async Task<IActionResult> UpdateCredentials(int id, [FromBody] HotelCredentialsUpdate update, CancellationToken ct)
    {
        var connStr = _configuration.GetConnectionString("ConnStr");
        if (string.IsNullOrWhiteSpace(connStr)) return StatusCode(500, "ConnStr not configured.");

        await using var connection = new SqlConnection(connStr);
        await connection.OpenAsync(ct);

        await using var selectCmd = new SqlCommand("SELECT OptionsJson FROM dbo.HotelSupplierProfiles WHERE Id = @id", connection);
        selectCmd.Parameters.AddWithValue("@id", id);
        var existingJsonObj = await selectCmd.ExecuteScalarAsync(ct);
        if (existingJsonObj == null) return NotFound(new { Message = $"Hotel profile with Id {id} not found." });

        var json = JObject.Parse(existingJsonObj.ToString() ?? "{}");

        if (!string.IsNullOrWhiteSpace(update.AgencyUserName)) json["AgencyUserName"] = update.AgencyUserName;
        if (!string.IsNullOrWhiteSpace(update.AgencyPassword)) json["AgencyPassword"] = update.AgencyPassword;
        if (!string.IsNullOrWhiteSpace(update.StaticUserName)) json["StaticUserName"] = update.StaticUserName;
        if (!string.IsNullOrWhiteSpace(update.StaticPassword)) json["StaticPassword"] = update.StaticPassword;
        if (!string.IsNullOrWhiteSpace(update.ClientId)) json["ClientId"] = update.ClientId;
        if (!string.IsNullOrWhiteSpace(update.EndUserIp)) json["EndUserIp"] = update.EndUserIp;
        if (!string.IsNullOrWhiteSpace(update.HotelSearchUrl)) json["HotelSearchUrl"] = update.HotelSearchUrl;
        if (!string.IsNullOrWhiteSpace(update.HotelPreBookUrl)) json["HotelPreBookUrl"] = update.HotelPreBookUrl;
        if (!string.IsNullOrWhiteSpace(update.HotelBookUrl)) json["HotelBookUrl"] = update.HotelBookUrl;
        if (!string.IsNullOrWhiteSpace(update.AuthenticateUrl)) json["AuthenticateUrl"] = update.AuthenticateUrl;

        await using var updateCmd = new SqlCommand(@"
            UPDATE dbo.HotelSupplierProfiles
            SET OptionsJson = @json,
                Version = Version + 1,
                UpdatedUtc = SYSUTCDATETIME()
            WHERE Id = @id", connection);

        updateCmd.Parameters.AddWithValue("@id", id);
        updateCmd.Parameters.AddWithValue("@json", json.ToString(Newtonsoft.Json.Formatting.None));
        await updateCmd.ExecuteNonQueryAsync(ct);

        HotelProfileStore.InvalidateCache();
        SupplierEnvironmentService.InvalidateCache();

        return Ok(new { Message = $"Hotel supplier profile {id} credentials updated successfully." });
    }

    [HttpGet("/api/environment/status")]
    public IActionResult GetEnvironmentStatus([FromServices] SupplierEnvironmentService envService)
    {
        var status = envService.GetStatus();
        return Ok(new
        {
            flight = status.FlightEnvironment,
            hotel = status.HotelEnvironment,
            isFlightLive = status.IsFlightLive,
            isHotelLive = status.IsHotelLive,
            isAllLive = status.IsAllLive,
            isAllTest = status.IsAllTest,
            updatedUtc = DateTime.UtcNow
        });
    }
}
