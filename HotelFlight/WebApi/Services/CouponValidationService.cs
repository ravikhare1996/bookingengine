using Microsoft.Extensions.Logging;
using WebApi.Models.Hotel;

namespace WebApi.Services
{
    public interface ICouponValidationService
    {
        Task<CouponValidationResponse> ValidateCouponAsync(CouponValidationRequest request);
    }

    public class CouponValidationService : ICouponValidationService
    {
        private readonly ILogger<CouponValidationService> _logger;
        // TODO: Inject your coupon repository/database service here
        // private readonly ICouponRepository _couponRepository;

        public CouponValidationService(ILogger<CouponValidationService> logger)
        {
            _logger = logger;
        }

        public async Task<CouponValidationResponse> ValidateCouponAsync(CouponValidationRequest request)
        {
            try
            {
                _logger.LogInformation(
                    "Validating coupon: {CouponCode} for price: {SellingPrice}, HotelCode: {HotelCode}",
                    request.CouponCode, request.SellingPrice, request.HotelCode);

                // Validate input
                if (string.IsNullOrWhiteSpace(request.CouponCode))
                {
                    return new CouponValidationResponse
                    {
                        Success = false,
                        Message = "Coupon code is required."
                    };
                }

                if (request.SellingPrice <= 0)
                {
                    return new CouponValidationResponse
                    {
                        Success = false,
                        Message = "Selling price must be greater than 0."
                    };
                }

                // TODO: Query coupon from database/external API
                // var coupon = await _couponRepository.GetCouponAsync(request.CouponCode);
                
                // MOCK IMPLEMENTATION (Replace with real DB/API call)
                var coupon = await GetCouponFromDatabaseAsync(request.CouponCode);

                if (coupon == null)
                {
                    _logger.LogWarning("Coupon not found: {CouponCode}", request.CouponCode);
                    return new CouponValidationResponse
                    {
                        Success = false,
                        Message = "Coupon code is invalid or expired."
                    };
                }

                // Validate coupon eligibility (date, usage count, etc.)
                if (!coupon.IsActive || DateTime.Parse(coupon.ExpiryDate) < DateTime.UtcNow)
                {
                    _logger.LogWarning("Coupon expired or inactive: {CouponCode}", request.CouponCode);
                    return new CouponValidationResponse
                    {
                        Success = false,
                        Message = "Coupon has expired."
                    };
                }

                // Validate hotel eligibility
                if (!string.IsNullOrEmpty(request.HotelCode) && !coupon.EligibleHotels.Contains(request.HotelCode))
                {
                    _logger.LogWarning("Coupon not applicable for hotel: {HotelCode}", request.HotelCode);
                    return new CouponValidationResponse
                    {
                        Success = false,
                        Message = "Coupon is not applicable for this hotel."
                    };
                }

                // Calculate discount
                decimal discountAmount = 0;
                if (coupon.DiscountType == "percentage")
                {
                    discountAmount = (request.SellingPrice * coupon.DiscountValue) / 100;
                }
                else if (coupon.DiscountType == "fixed")
                {
                    discountAmount = coupon.DiscountValue;
                }

                // Apply max discount cap if exists
                if (coupon.MaxDiscountAmount > 0 && discountAmount > coupon.MaxDiscountAmount)
                {
                    discountAmount = coupon.MaxDiscountAmount;
                }

                decimal finalPrice = request.SellingPrice - discountAmount;

                _logger.LogInformation(
                    "Coupon validated successfully. Discount: {DiscountAmount}, Final Price: {FinalPrice}",
                    discountAmount, finalPrice);

                return new CouponValidationResponse
                {
                    Success = true,
                    CouponCode = request.CouponCode,
                    DiscountAmount = discountAmount,
                    FinalPrice = finalPrice,
                    Message = "Coupon applied successfully!"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating coupon: {CouponCode}", request.CouponCode);
                return new CouponValidationResponse
                {
                    Success = false,
                    Message = "Error validating coupon. Please try again."
                };
            }
        }

        // MOCK: Replace with actual database/API call
        private async Task<CouponModel> GetCouponFromDatabaseAsync(string couponCode)
        {
            // TODO: Implement actual coupon database fetch
            await Task.Delay(100); // Simulate DB call

            // Example mock data
            if (couponCode == "IN_MOROCCO10")
            {
                return new CouponModel
                {
                    CouponCode = "IN_MOROCCO10",
                    DiscountType = "fixed",
                    DiscountValue = 1000,
                    MaxDiscountAmount = 1500,
                    ExpiryDate = DateTime.UtcNow.AddDays(30).ToString("yyyy-MM-dd"),
                    IsActive = true,
                    EligibleHotels = new List<string> { "HOTEL001", "HOTEL002" }
                };
            }

            return null;
        }
    }

    // Internal model for coupon data
    public class CouponModel
    {
        public string CouponCode { get; set; }
        public string DiscountType { get; set; }      // "percentage" or "fixed"
        public decimal DiscountValue { get; set; }
        public decimal MaxDiscountAmount { get; set; }
        public string ExpiryDate { get; set; }
        public bool IsActive { get; set; }
        public List<string> EligibleHotels { get; set; }
    }
}