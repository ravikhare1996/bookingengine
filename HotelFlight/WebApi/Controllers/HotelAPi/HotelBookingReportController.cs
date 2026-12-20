using Microsoft.AspNetCore.Mvc;
using WebApi.Models.HotelAPi;
using WebApi.Services;
namespace WebApi.Controllers.HotelAPi;
[ApiController]
[Route("api/admin/hotel-bookings")]
public sealed class HotelBookingReportController(HotelBookingReports reports):ControllerBase
{
    [HttpPost("report")]
    public async Task<IActionResult> Report(HotelBookingReportRequest request,CancellationToken ct)
    {try{return Ok(await reports.Report(request,ct));}catch(ArgumentException ex){return BadRequest(new {message=ex.Message});}}
    [HttpGet("{bookingId:int}")]
    public async Task<IActionResult> Detail(int bookingId,CancellationToken ct)
    {
        if(bookingId<=0)return BadRequest();
        try{return await reports.Detail(bookingId,ct) is {} result?Ok(result):NotFound();}
        catch(InvalidOperationException ex){return Conflict(new {message=ex.Message});}
    }
}
