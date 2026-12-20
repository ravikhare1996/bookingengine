using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace WebApi.Controllers.HotelAPi;

[ApiController]
[Route("api/hotels")]
public class HotelExtrasController(IConfiguration configuration) : ControllerBase
{
    [HttpGet("capabilities")]
    public IActionResult Capabilities() => Ok(new
    {
        globalFiltering = true, searchSnapshots = true, snapshotLifetimeMinutes = 10,
        coupons = false, smartSearch = false, currencyConversion = "DisplayOnlyDatabaseRates",
        guardianPan = false, specialRequests = false, internalRemarks = false,
        unsupportedMetadata = new[] { "brand", "locality", "propertyType", "reviews", "imageCategories", "amenityCategories" }
    });

    [HttpGet("coupons")]
    [HttpPost("coupons/apply")]
    public IActionResult Coupons() => StatusCode(501, new { code = "CouponsNotConfigured", message = "Coupon eligibility and authoritative discount rules are not configured.", available = false });

    [HttpPost("smart-search")]
    public IActionResult SmartSearch() => StatusCode(501, new { code = "SmartSearchNotConfigured", message = "Natural-language search is not configured. Use searchCityCountry and structured search filters.", available = false });

    [HttpGet("currencies")]
    public async Task<IActionResult> Currencies(CancellationToken ct)
    {
        var rates = await LoadRates(ct);
        return Ok(new { currencies = rates.Keys.Order().ToArray(), ratesToInr = rates, fetchedAt = DateTime.UtcNow, rateAsOf = (DateTime?)null, displayOnly = true });
    }

    [HttpGet("currency/convert")]
    public async Task<IActionResult> ConvertCurrency([FromQuery] string from, [FromQuery] string to, [FromQuery] decimal amount, CancellationToken ct)
    {
        if (amount < 0 || from.Length != 3 || to.Length != 3) return BadRequest(new { code = "InvalidConversion", message = "Supply currency codes and a nonnegative amount." });
        var rates = await LoadRates(ct);
        if (!rates.TryGetValue(from, out var source) || !rates.TryGetValue(to, out var target))
            return BadRequest(new { code = "CurrencyUnavailable", message = "No configured rate for the selected currency." });
        try
        {
            var rate = source / target;
            return Ok(new { from = from.ToUpperInvariant(), to = to.ToUpperInvariant(), amount, convertedAmount = amount * rate, rate, fetchedAt = DateTime.UtcNow, rateAsOf = (DateTime?)null, displayOnly = true });
        }
        catch (OverflowException) { return BadRequest(new { code = "AmountOutOfRange" }); }
    }

    private async Task<Dictionary<string, decimal>> LoadRates(CancellationToken ct)
    {
        using var connection = new SqlConnection(configuration.GetConnectionString("ConnStr"));
        using var command = new SqlCommand("SELECT Currency, RateToINR FROM HMS.CurrencyRates WHERE RateToINR > 0", connection);
        await connection.OpenAsync(ct);
        using var reader = await command.ExecuteReaderAsync(ct);
        var rates = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
        while (await reader.ReadAsync(ct)) rates[reader.GetString(0).Trim().ToUpperInvariant()] = reader.GetDecimal(1);
        rates["INR"] = 1;
        return rates;
    }
}
