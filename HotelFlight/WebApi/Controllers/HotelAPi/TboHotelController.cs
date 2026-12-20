using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using TboApiIntegration;
using WebApi.Models.HotelAPi;
using WebApi.Services;
namespace WebApi.Controllers.HotelAPi
{

    [ApiController]
    [Route("api/[controller]")]
    public class TboController : ControllerBase
    {
        private readonly HotelsClient _hotelsClient;
        private readonly TokenManager _tokenManager;
        public TboController(HotelsClient hotelsClient, TokenManager tokenManager)
        {
            _hotelsClient = hotelsClient;
            _tokenManager = tokenManager;
        }
        [HttpPost("authenticate")]
        public async Task<IActionResult> Authenticate()
        {
            await _tokenManager.AuthenticateAsync();
            return Ok("Authenticated");
        }
        [HttpGet("countries")]
        public async Task<IActionResult> GetCountries()
            => Ok(await _hotelsClient.GetCountriesAsync());

        [HttpGet("cities")]
        public async Task<IActionResult> GetCities(string countryCode)
        {
            try
            {
                var result = await _hotelsClient.GetCitiesAsync(countryCode);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error fetching cities: {ex.Message}");
            }
        }
        [HttpGet("hotel-codes")]
        public async Task<IActionResult> GetHotelCodes([FromQuery] int cityCode)
        {
            try
            {
                var result = await _hotelsClient.GetHotelCodesAsync(cityCode);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        [HttpGet("hotels")]
        [ProducesResponseType(typeof(GetHotelResultResponse), 200)]
        [ProducesResponseType(502)]
        [ProducesResponseType(500)]
        //public async Task<IActionResult> GetHotelDetails([FromQuery] int hotelCode)
        //{
        //    try
        //    {
        //        var result = await GetHotelDetailsAsync(hotelCode);
        //        return Ok(result);
        //    }
        //    catch (HttpRequestException ex)
        //    {
        //        return StatusCode(502, new { message = "Error while calling TBO HotelDetails API", details = ex.Message });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { message = "Internal server error", details = ex.Message });
        //    }
        //}

        

        [HttpPost("search-hotels")]
        public async Task<IActionResult> SearchHotels([FromBody] GetHotelResultRequest searchRequest)
        {
            try
            {
                var result = await _hotelsClient.SearchHotelsAsync(searchRequest);

                // ✅ Always return full JSON (even if Hotels = null)
                return Ok(result);
            }
            catch (JsonSerializationException ex)
            {
                return StatusCode(500, new
                {
                    message = "Model parsing error",
                    details = ex.Message
                });
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(500, new
                {
                    message = "API call failed",
                    details = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Internal server error",
                    details = ex.Message
                });
            }
        }



        [HttpGet("agencyBalance")]
        public async Task<IActionResult> GetAgencyBalance()
            => Ok(await _hotelsClient.GetAgencyBalanceAsync());
    }

}
