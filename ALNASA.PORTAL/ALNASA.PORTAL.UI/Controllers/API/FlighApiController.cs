using System;
using System.Collections.Generic;

using ALNASA.PORTAL.BLL.Flight; 

namespace ALNASA.PORTAL.UI.Controllers.API
{
    [Route("api/FlightApi")]
    public class FlightApiController : ApiController
    {
        [HttpGet]
        [Route("GetFlightFromCities")]
        public IHttpActionResult GetFlightFromCities(string term)
        {
            try
            {
                FlightSearchManager flightManager = new FlightSearchManager();
                var cities = flightManager.GetFlightFromCities(term);
                return Ok(cities);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
    }
}
