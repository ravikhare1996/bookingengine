using Microsoft.AspNetCore.Mvc;
using WebApi.Models.HotelAPi;
using WebApi.Services;

namespace WebApi.Controllers.HotelAPi;

[ApiController]
[Route("api/admin/master-sync")]
public sealed class MasterSyncReportController : ControllerBase
{
    private readonly MasterSyncReportService _service;
    public MasterSyncReportController(MasterSyncReportService service) => _service = service;

    [HttpGet("report")]
    [HttpPost("report")]
    public async Task<IActionResult> Report([FromBody] MasterSyncReportRequest? request, [FromQuery] string? cityIds, CancellationToken cancellationToken)
    {
        request ??= new MasterSyncReportRequest();
        request.CityIds ??= new List<int>();
        if (request.CityIds.Count == 0 && !string.IsNullOrWhiteSpace(cityIds))
        {
            request.CityIds = cityIds.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(s => int.TryParse(s, out var id) ? id : 0)
                .Where(id => id > 0)
                .ToList();
        }
        return Ok(new { GeneratedAtUtc = DateTime.UtcNow, Cities = await _service.GetAsync(request, cancellationToken) });
    }

    [HttpGet("cities-search")]
    public async Task<IActionResult> CitiesSearch([FromQuery] string? term, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(term))
            return Ok(Array.Empty<object>());

        return Ok(await _service.SearchCitiesAsync(term.Trim(), cancellationToken));
    }
}
