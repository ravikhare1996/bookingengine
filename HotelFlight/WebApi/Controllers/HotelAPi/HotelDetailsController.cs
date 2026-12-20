using Microsoft.AspNetCore.Mvc;
using WebApi.Models.HotelAPi;
using WebApi.Models.HotelDetail;
using WebApi.Services;

namespace WebApi.Controllers.HotelAPi
{
    [ApiController]
    [Route("api/hotels")]
    public class HotelDetailsController : ControllerBase
    {
        private readonly HotelDetailsFacadeService _service;

        public HotelDetailsController(HotelDetailsFacadeService service)
        {
            _service = service;
        }

        [HttpPost("{hotelCode}/details")]
        public async Task<IActionResult> GetDetails(long hotelCode, [FromBody] Models.HotelDetail.HotelDetailsRequest request)
        {
            if (hotelCode <= 0) return BadRequest("Select a valid hotel code.");
            try { return Ok(await _service.GetHotelDetailsAsync(hotelCode, request)); }
            catch (KeyNotFoundException) { return NotFound("Hotel not found in the static master."); }
            catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        }
    }

}
