using Microsoft.AspNetCore.Mvc;
using WebApi.Models.Hotel;
using WebApi.Models.HotelAPi;
using WebApi.Models.HotelDetail;
using WebApi.Models.HotelSearch;
using WebApi.Services;

namespace WebApi.Controllers.HotelApi
{
    [Route("api/hotel")]
    [ApiController]
    public class HotelCouponController : ControllerBase
    {
        private readonly ICouponValidationService _couponService;
        private readonly HotelAvailabilityService _availabilityService;
        private readonly ILogger<HotelCouponController> _logger;

        // ✅ Agency account currency (constant - change if needed)
        private const string AGENCY_CURRENCY = "INR";

        public HotelCouponController(
            ICouponValidationService couponService,
            HotelAvailabilityService availabilityService,
            ILogger<HotelCouponController> logger)
        {
            _couponService = couponService;
            _availabilityService = availabilityService;
            _logger = logger;
        }

        [HttpPost("validate-coupon")]
        public async Task<IActionResult> ValidateCoupon([FromBody] CouponValidationRequest request)
        {
            if (request == null)
                return BadRequest(new { Success = false, Message = "Request body is required." });

            if (string.IsNullOrWhiteSpace(request.CouponCode))
                return BadRequest(new { Success = false, Message = "Coupon code is required." });

            if (request.SellingPrice <= 0)
                return BadRequest(new { Success = false, Message = "Selling price must be greater than 0." });

            try
            {
                _logger.LogInformation(
                    "Validating coupon {CouponCode} for hotel {HotelCode}, price {SellingPrice} {Currency}",
                    request.CouponCode, request.HotelCode, request.SellingPrice, request.HotelCode);

                var couponResponse = await _couponService.ValidateCouponAsync(request);

                if (!couponResponse.Success)
                {
                    _logger.LogWarning("Coupon validation failed: {Message}", couponResponse.Message);
                    return BadRequest(couponResponse);
                }

                return Ok(couponResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating coupon {CouponCode}", request.CouponCode);
                return StatusCode(500, new { Success = false, Message = "Internal server error." });
            }
        }

        [HttpPost("pre-book-validate")]
        public async Task<IActionResult> PreBookValidate([FromBody] PreBookValidationRequest request)
        {
            if (request == null)
                return BadRequest(new { Success = false, Message = "Request body is required." });

            if (string.IsNullOrWhiteSpace(request.BookingCode) || request.HotelCode <= 0)
                return BadRequest(new { Success = false, Message = "BookingCode and HotelCode are required." });

            try
            {
                // ✅ FIX: Log actual currency received from frontend
                _logger.LogInformation(
                    "Pre-booking validation: BookingCode={BookingCode}, HotelCode={HotelCode}, ExpectedPrice={ExpectedPrice}, ExpectedCurrency={ExpectedCurrency}",
                    request.BookingCode, request.HotelCode, request.ExpectedSellingPrice, request.ExpectedCurrency);

                // ✅ CRITICAL FIX: Normalize currency to Agency Currency (INR)
                // TBO agency accounts operate in INR, so always convert frontend currency to INR
                string normalizedCurrency = NormalizeCurrencyToAgencyCurrency(request.ExpectedCurrency);
                
                _logger.LogWarning(
                    "Currency normalization: Frontend sent {FrontendCurrency}, TBO will receive {NormalizedCurrency}",
                    request.ExpectedCurrency, normalizedCurrency);

                // Convert rooms
                var convertedRooms = request.Rooms?.Select(r => new TboPaxRoom
                {
                    Adults = r.Adults,
                    Children = r.Children,
                    ChildrenAges = r.ChildrenAges
                }).ToList() ?? new List<TboPaxRoom>();

                // Create request with normalized currency
                var hotelDetailsRequest = new WebApi.Models.HotelDetail.HotelDetailsRequest
                {
                    CheckIn = request.CheckIn,
                    CheckOut = request.CheckOut,
                    NoOfRooms = request.NoOfRooms,
                    GuestNationality = request.GuestNationality,
                    Rooms = convertedRooms
                };

                // Re-fetch availability to verify booking code is still valid
                var availability = await _availabilityService.GetAvailabilityAsync(
                    request.HotelCode,
                    hotelDetailsRequest);

                // Check if availability failed (API error or stale offer)
                if (availability.AvailabilityCheckFailed)
                {
                    _logger.LogWarning(
                        "Availability check failed for BookingCode={BookingCode}. Offer may be stale. Currency: {Currency}",
                        request.BookingCode, normalizedCurrency);
                    return StatusCode(502, new
                    {
                        Success = false,
                        Message = "Hotel offer could not be verified. Please search again for a fresh room offer.",
                        TraceId = HttpContext.TraceIdentifier,
                        DebugInfo = $"Currency sent to TBO: {normalizedCurrency}"
                    });
                }

                if (!availability.IsAvailable)
                {
                    _logger.LogWarning("No rooms available for BookingCode={BookingCode}", request.BookingCode);
                    return BadRequest(new
                    {
                        Success = false,
                        Message = "Room is no longer available. Please search again."
                    });
                }

                // Find matching room by booking code
                var matchingRoom = availability.Rooms?.FirstOrDefault(r => r.BookingCode == request.BookingCode);

                if (matchingRoom == null)
                {
                    _logger.LogWarning("BookingCode not found in fresh search: {BookingCode}", request.BookingCode);
                    return BadRequest(new
                    {
                        Success = false,
                        Message = "Booking code not found. Room may have been sold out."
                    });
                }

                // Verify price hasn't changed significantly (allow 1% variance)
                decimal priceVariance = Math.Abs(matchingRoom.Price - request.ExpectedSellingPrice);
                decimal maxVariance = request.ExpectedSellingPrice * 0.01m;

                if (priceVariance > maxVariance)
                {
                    _logger.LogWarning(
                        "Price mismatch for BookingCode={BookingCode}. Expected: {ExpectedPrice}, Current: {CurrentPrice}",
                        request.BookingCode, request.ExpectedSellingPrice, matchingRoom.Price);
                    return BadRequest(new
                    {
                        Success = false,
                        Message = "Room price has changed. Please confirm the new price before proceeding.",
                        OldPrice = request.ExpectedSellingPrice,
                        NewPrice = matchingRoom.Price
                    });
                }

                _logger.LogInformation(
                    "Pre-booking validation successful for BookingCode={BookingCode}. Currency normalized: {OriginalCurrency} → {NormalizedCurrency}",
                    request.BookingCode, request.ExpectedCurrency, normalizedCurrency);

                return Ok(new
                {
                    Success = true,
                    Message = "Offer is valid and ready for booking.",
                    Room = new
                    {
                        BookingCode = matchingRoom.BookingCode,
                        RoomName = matchingRoom.RoomName,
                        Price = matchingRoom.Price,
                        Currency = normalizedCurrency,  // ✅ Return normalized currency
                        IsRefundable = matchingRoom.IsRefundable
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in pre-booking validation for BookingCode={BookingCode}", 
                    request.BookingCode);
                return StatusCode(500, new
                {
                    Success = false,
                    Message = "Error validating offer. Please try again."
                });
            }
        }

        // ✅ NEW HELPER: Normalize currency to Agency Currency
        private string NormalizeCurrencyToAgencyCurrency(string frontendCurrency)
        {
            // If frontend sends any currency other than INR, convert to INR
            // because TBO agency account operates in INR
            if (string.IsNullOrWhiteSpace(frontendCurrency))
            {
                _logger.LogWarning("Frontend currency is empty, defaulting to {AgencyCurrency}", AGENCY_CURRENCY);
                return AGENCY_CURRENCY;
            }

            if (frontendCurrency.Equals("INR", StringComparison.OrdinalIgnoreCase))
            {
                return "INR";
            }

            // ✅ CRITICAL: Any other currency → convert to INR for TBO API
            _logger.LogWarning(
                "Converting frontend currency {FrontendCurrency} to agency currency {AgencyCurrency}",
                frontendCurrency, AGENCY_CURRENCY);

            return AGENCY_CURRENCY;
        }
    }
}