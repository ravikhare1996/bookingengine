using ALNASA.PORTAL.WebAPI.DAL.Flight;
using ALNASA.PORTAL.WebAPI.Models.Flight;
using Microsoft.AspNetCore.Mvc;

namespace ALNASA.PORTAL.WebAPI.Controllers.FlightAPI
{
    [ApiController]
    [Route("api/[controller]")]
    public class GetFlightSearchController : ControllerBase
    {
        private readonly GetFlightDAL _dal;

        public GetFlightSearchController(IConfiguration configuration)
        {
            _dal = new GetFlightDAL(configuration);
        }
        [HttpGet("GetFlightFromCities")]
        public IActionResult GetFlightFromCities([FromQuery] string term)
        {
            if (string.IsNullOrWhiteSpace(term))
            {
                return BadRequest("Search term is required.");
            }

            try
            {
                var result = _dal.GetFlightFromCities(term);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpGet("GetFlightToCities")]
        public IActionResult GetFlightToCities([FromQuery] string term) 
        {
            if(string.IsNullOrWhiteSpace(term))
            {
                return BadRequest("Search term is required");
            }
            try
            {
                var result = _dal.GetFlightToCities(term);
                return Ok(result);
            }
            catch(Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

    }
}
