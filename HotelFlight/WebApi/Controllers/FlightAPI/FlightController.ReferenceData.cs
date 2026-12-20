using Microsoft.AspNetCore.Mvc;
using WebApi.Models.HotelAPi;

namespace WebApi.Controllers.FlightAPI;

public partial class FlightController
{
    [HttpGet("GetFlightFromCities")]
    public async Task<IActionResult> GetFlightFromCities(
        [FromQuery] string? term,
        [FromQuery] string? code,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(term)) return BadRequest("Search term is required.");
        try
        {
            var result = await _dal.GetFlightFromCitiesAsync(term, code, cancellationToken);
            return Ok(result);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            return StatusCode(499, new { Message = "Request was cancelled." });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Flight city lookup failed: {ex.Message}");
            return StatusCode(503, new { Message = "Flight reference data is temporarily unavailable." });
        }
    }

    [HttpGet("search-country")]
    public async Task<IActionResult> SearchCountry([FromQuery] string? term, CancellationToken cancellationToken)
    {
        try
        {
            term ??= string.Empty;
            var result = await _dal.GetCountriesAsync(term, cancellationToken);
            return Ok(result);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            return StatusCode(499, new { Message = "Request was cancelled." });
        }
        catch
        {
            return StatusCode(503, new { Message = "Flight reference data is temporarily unavailable." });
        }
    }

    [HttpGet("country")]
    public async Task<IActionResult> GetAllCountries(CancellationToken cancellationToken)
    {
        try
        {
            var countries = await _dal.GetAllHotelCountriesAsync(cancellationToken);
            return Ok(new
            {
                Status = 200,
                Message = "Country list fetched successfully",
                Data = countries
            });
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            return StatusCode(499, new { Message = "Request was cancelled." });
        }
        catch
        {
            return StatusCode(503, new { Message = "Country list is temporarily unavailable." });
        }
    }

    [HttpGet("country/search/{searchText}")]
    public async Task<IActionResult> SearchCountries(
        string searchText,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(searchText))
            return BadRequest(new { Status = 400, Message = "Search text is required." });

        try
        {
            var countries = await _dal.SearchHotelCountriesAsync(searchText.Trim(), cancellationToken);
            if (countries.Count == 0)
                return NotFound(new { Status = 404, Message = "No matching countries found" });

            return Ok(new
            {
                Status = 200,
                Message = "Countries fetched successfully",
                Data = countries
            });
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            return StatusCode(499, new { Message = "Request was cancelled." });
        }
        catch
        {
            return StatusCode(503, new { Message = "Country search is temporarily unavailable." });
        }
    }

    [HttpGet("cities")]
    public async Task<IActionResult> GetCitiesByCountry(string? countryCode, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(countryCode))
            return BadRequest("CountryCode is required");

        try
        {
            var result = await _dal.GetCitiesByCountryAsync(countryCode, cancellationToken);
            return Ok(result);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            return StatusCode(499, new { Message = "Request was cancelled." });
        }
        catch
        {
            return StatusCode(503, new { Message = "Flight reference data is temporarily unavailable." });
        }
    }
}
