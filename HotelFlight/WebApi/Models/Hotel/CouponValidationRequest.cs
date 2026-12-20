namespace WebApi.Models.Hotel
{
    public class CouponValidationRequest
    {
        public string CouponCode { get; set; }
        public decimal SellingPrice { get; set; }
        public string HotelCode { get; set; }
        public int CityId { get; set; }
    }

    public class CouponValidationResponse
    {
        public bool Success { get; set; }
        public string CouponCode { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal FinalPrice { get; set; }
        public string Message { get; set; }
    }
}