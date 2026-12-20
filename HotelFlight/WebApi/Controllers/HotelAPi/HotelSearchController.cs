using Microsoft.AspNetCore.Mvc;
using WebApi.Models.HotelDetail;
using WebApi.Models.HotelSearch;
using WebApi.PriceHint;
using WebApi.Services;

namespace WebApi.Controllers.HotelAPi;

[ApiController]
[Route("api/hotels")]
public class HotelSearchController : ControllerBase
{
    private readonly HotelSearchService _service;
    public HotelSearchController(HotelSearchService service) => _service = service;

    [HttpPost("search")]
    public async Task<IActionResult> Search([FromBody] HotelSearchRequest request, CancellationToken cancellationToken)
    {
        try { return Ok(await _service.SearchAsync(request, cancellationToken)); }
        catch (ArgumentException ex) { return BadRequest(new { code = "InvalidSearch", message = ex.Message }); }
        catch (KeyNotFoundException ex) { return StatusCode(410, new { code = "SearchExpired", message = ex.Message }); }
        catch (TboHotelSearchException)
        {
            return Problem(statusCode: 502, title: "Hotel supplier search failed",
                detail: "Availability could not be checked. Retry or contact support. This does not mean the hotels are sold out.");
        }
    }

    [HttpGet("searchCityCountry")]
    public async Task<IActionResult> SearchCityCountry([FromQuery] string? term, int page = 1, int pageSize = 10, string? countryCode = null)
    {
        if (page < 1 || pageSize is < 1 or > 100 || (long)(page - 1) * pageSize > int.MaxValue || term?.Length > 100)
            return BadRequest("Invalid search term or pagination.");
        if (countryCode != null && (countryCode.Length != 2 || !countryCode.All(char.IsAsciiLetter)))
            return BadRequest("countryCode must contain two letters.");
        if (string.IsNullOrWhiteSpace(term)) return Ok(new { results = Array.Empty<object>(), items = Array.Empty<object>(), hasMore = false });
        var locations = await _service.SearchAsync(new LocationSearchRequest
        { SearchText = term.Trim(), Page = page, PageSize = pageSize, CountryCode = countryCode?.ToUpperInvariant() });
        var following = (long)page * pageSize <= int.MaxValue && page < int.MaxValue
            ? await _service.SearchAsync(new LocationSearchRequest
              { SearchText = term.Trim(), Page = page + 1, PageSize = pageSize, CountryCode = countryCode?.ToUpperInvariant() })
            : new List<LocationSearchResultDto>();
        return Ok(new
        {
            results = locations.Select(x => new { id = x.CityId, text = x.DisplayText, countryCode = x.CountryCode, hotelCount = x.HotelCount }),
            items = locations.Select(x => new { type = "city", x.CityId, x.CityName, x.CountryCode, x.CountryName, x.DisplayText, x.HotelCount }),
            hasMore = following.Count > 0
        });
    }
}
