//using Microsoft.AspNetCore.Mvc;
//using TBOHotel;
//using WebApi.DAL.HotelAPi;
//using WebApi.Models.HotelAPi;

//namespace WebApi.Controllers.HotelAPi
//{
//    public class HotelController : ControllerBase
//    {
//        private readonly GetHotelDal _dal;
//        public readonly string validationErrors;

//        public HotelController(IConfiguration configuration)
//        {
//            _dal = new GetHotelDal(configuration);
//        }
//        [HttpGet("GetHotelFromCities")]
//        public IActionResult GetHotelFromCities([FromQuery] string term)
//        {
//            if (string.IsNullOrWhiteSpace(term))
//            {
//                return BadRequest("Search term is required.");
//            }
//            try
//            {
//                var result = _dal.GetHotelFromCities(term);
//                return Ok(result);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, ex.Message);
//            }
//        }

//        //public async Task<ActionResult<SearchResponse>> SearchHotelAsync([FromBody] HotelObject.SearchRequest searchRequest)
//        //{
//        //    if (searchRequest == null || string.IsNullOrWhiteSpace(searchRequest.TokenId)) {
//        //        return BadRequest(new SearchResponse
//        //        {
//        //            Success = false,
//        //            Message = "Search Request is null or Missing Required Filed",
//        //            response = new TBOFlight.ResponseDto(),
//        //            TotalResults = 0
//        //        });
//        //    }
//        //    try
//        //    {
//        //        var HoteSearchTBo = new HotelSearchTBO();

//        //    }


//        //}
//    }
//}
