//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc;

//using WebApi.Models.HotelAPi;
//using WebApi.Services;
//namespace WebApi.Controllers.HotelAPi
//{
//    [ApiController]
//    [Route("api/[controller]")]
//    public class TBOController : ControllerBase
//    {
//        private readonly TBOApiService _tboService;

//        public TBOController(TBOApiService tboService)
//        {
//            _tboService = tboService;
//        }

//        [HttpGet("FullFlow")]
//        public async Task<IActionResult> FullFlow()
//        {
//            try
//            {
//                // 1️⃣ Authenticate
//                var authResponse = await _tboService.AuthenticateAsync("ApiIntegrationNew", "SpaceKnight", "Spaceknight@123", "103.120.179.213");
//                if (authResponse.Status != 1)
//                    return BadRequest(authResponse.Error?.ErrorMessage);

//                // 2️⃣ Get Country List
//                var countries = await _tboService.GetCountryListAsync("TBOStaticAPITest", "Tbo@11530818");

//                // Pick first country for demo
//                var countryCode = countries.CountryList.First().Code;

//                // 3️⃣ Get City List
//                var cities = await _tboService.GetCityListAsync(countryCode, "TBOStaticAPITest", "Tbo@11530818");

//                // Pick first city for demo
//                var cityCode = cities.CityList.First().Code;

//                // 4️⃣ Get TBO Hotel Code List
//                var hotelList = await _tboService.GetTBOHotelCodeListAsync(cityCode, "TBOStaticAPITest", "Tbo@11530818");

//                // Pick first hotel for demo
//                var hotelCode = hotelList.Hotels.First().HotelCode;

//                // 5️⃣ Get Hotel Details
//                var hotelDetails = await _tboService.GetHotelDetailsAsync(hotelCode, "EN", "TBOStaticAPITest", "Tbo@11530818");

//                // 6️⃣ Get Hotel Result (Search Availability) demo
//                var hotelResultRequest = new GetHotelResultRequest
//                {
//                    CheckIn = DateTime.Today.AddDays(1).ToString("yyyy-MM-dd"),
//                    CheckOut = DateTime.Today.AddDays(2).ToString("yyyy-MM-dd"),
//                    HotelCodes = hotelCode.ToString(),
//                    GuestNationality = "AE",
//                    NoOfRooms = 1,
//                    PaxRooms = new List<PaxRoom> { new PaxRoom { Adults = 2, Children = 0 } },
//                    ResponseTime = 30
//                };

//                var hotelResult = await _tboService.GetHotelResultAsync(hotelResultRequest);

//                // 7️⃣ Logout
//                await _tboService.LogoutAsync("ApiIntegrationNew", authResponse.Member.AgencyId, authResponse.Member.MemberId, "127.0.0.1");

//                return Ok(new { authResponse, countries, cities, hotelList, hotelDetails, hotelResult });
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, ex.Message);
//            }
//        }
//    }
//}
