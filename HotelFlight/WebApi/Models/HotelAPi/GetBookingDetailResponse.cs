using Newtonsoft.Json;
using static CommonTbo.generaltbo;

namespace WebApi.Models.HotelAPi
{
    // Reuse the actual supplier result: Rooms is an array and itinerary fields are at the root.
    public class GetBookingDetailResponse : GetBookingDetailResult
    {
        public string BookingReferenceNo { get => BookingRefNo; set => BookingRefNo = value; }
        public bool IsPerStay { get; set; }
    }
    public class RoomDetail
    {
        public int AdultCount { get; set; }
        public int ChildCount { get; set; }

        public List<HotelPassengerDetail> HotelPassenger { get; set; }

        public bool RequireAllPaxDetails { get; set; }

        public List<DayRateDetail> DayRates { get; set; }

        public decimal NetAmount { get; set; }
        public string CancellationPolicy { get; set; }
        public string LastCancellationDate { get; set; }

        public string HotelPolicyDetails { get; set; }

        public DateTime InvoiceCreatedOn { get; set; }
        public string InvoiceNo { get; set; }

        public string HotelConfirmationNo { get; set; }
        public string HotelName { get; set; }
        public int StarRating { get; set; }

        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string City { get; set; }

        public string CheckInDate { get; set; }
        public string CheckOutDate { get; set; }
        public string BookingDate { get; set; }

        public int NoOfRooms { get; set; }

        public string SpecialRequest { get; set; }
        public bool IsDomestic { get; set; }

        public string AgentReferenceNo { get; set; }

        public ResponseStatus ResponseStatus { get; set; }

        public Error Error { get; set; }
    }
    public class HotelPassengerDetail
    {
        public string Age { get; set; }
        public string Email { get; set; }

        public string Title { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }

        public PaxType PaxType { get; set; }
        public bool LeadPassenger { get; set; }

        public DateTime PassportExpDate { get; set; }
        public DateTime PassportIssueDate { get; set; }
        public string PassportNo { get; set; }

        public string Phoneno { get; set; }
    }


    public class GetBookingDetailResult
    {
        [JsonProperty("VoucherStatus")]
        public bool VoucherStatus { get; set; }

        [JsonProperty("ResponseStatus")]
        public int ResponseStatus { get; set; }

        // ✅ RE-USED from BookResponse
        [JsonProperty("Error")]
        public ErrorDetails Error { get; set; }

        [JsonProperty("TraceId")]
        public string TraceId { get; set; }

        [JsonProperty("Status")]
        public int Status { get; set; }

        [JsonProperty("HotelBookingStatus")]
        public string HotelBookingStatus { get; set; }

        [JsonProperty("ConfirmationNo")]
        public string ConfirmationNo { get; set; }

        [JsonProperty("BookingRefNo")]
        public string BookingRefNo { get; set; }

        [JsonProperty("BookingId")]
        public int BookingId { get; set; }

        [JsonProperty("IsPriceChanged")]
        public bool IsPriceChanged { get; set; }

        [JsonProperty("IsCancellationPolicyChanged")]
        public bool IsCancellationPolicyChanged { get; set; }

        // ⚠️ NEW CLASS: Yeh 'Room' class se alag hai
        [JsonProperty("Rooms")]
        public List<BookingDetailRoom> Rooms { get; set; }

        [JsonProperty("NetAmount")]
        public double NetAmount { get; set; }

        [JsonProperty("TotalFare")]
        public double? TotalFare { get; set; }
        public string? Currency { get; set; }

        [JsonProperty("TotalTax")]
        public double? TotalTax { get; set; }

        [JsonProperty("NetTax")]
        public double NetTax { get; set; }

        [JsonProperty("AgentRemarks")]
        public string AgentRemarks { get; set; }

        [JsonProperty("BookingHistory")]
        public List<BookingHistory> BookingHistory { get; set; }

        [JsonProperty("BookingSource")]
        public string BookingSource { get; set; }

        [JsonProperty("CreditNoteGSTIN")]
        public string CreditNoteGSTIN { get; set; }

        [JsonProperty("GSTIN")]
        public string GSTIN { get; set; }

        [JsonProperty("GuestNationality")]
        public string GuestNationality { get; set; }

        [JsonProperty("HotelPolicyDetail")]
        public string HotelPolicyDetail { get; set; }

        [JsonProperty("IntHotelPassportDetails")]
        public object IntHotelPassportDetails { get; set; }

        [JsonProperty("InvoiceAmount")]
        public double InvoiceAmount { get; set; }

        [JsonProperty("InvoiceCreatedOn")]
        public string InvoiceCreatedOn { get; set; }

        [JsonProperty("InvoiceNo")]
        public string InvoiceNo { get; set; }

        [JsonProperty("IsCorporate")]
        public bool IsCorporate { get; set; }

        [JsonProperty("LastCancellationDeadline")]
        public string LastCancellationDeadline { get; set; }

        [JsonProperty("HotelConfirmationNo")]
        public string HotelConfirmationNo { get; set; }

        [JsonProperty("HotelCode")]
        public string HotelCode { get; set; }

        [JsonProperty("HotelId")]
        public int HotelId { get; set; }

        [JsonProperty("HotelName")]
        public string HotelName { get; set; }

        [JsonProperty("TBOHotelCode")]
        public string TBOHotelCode { get; set; }

        [JsonProperty("StarRating")]
        public int StarRating { get; set; }

        [JsonProperty("AddressLine1")]
        public string AddressLine1 { get; set; }

        [JsonProperty("AddressLine2")]
        public string AddressLine2 { get; set; }

        [JsonProperty("CountryCode")]
        public string CountryCode { get; set; }

        [JsonProperty("Latitude")]
        public string Latitude { get; set; }

        [JsonProperty("Longitude")]
        public string Longitude { get; set; }

        [JsonProperty("City")]
        public string City { get; set; }

        [JsonProperty("CityId")]
        public int CityId { get; set; }

        [JsonProperty("CheckInDate")]
        public string CheckInDate { get; set; }

        [JsonProperty("InitialCheckInDate")]
        public string InitialCheckInDate { get; set; }

        [JsonProperty("CheckOutDate")]
        public string CheckOutDate { get; set; }

        [JsonProperty("InitialCheckOutDate")]
        public string InitialCheckOutDate { get; set; }

        [JsonProperty("LastCancellationDate")]
        public string LastCancellationDate { get; set; }

        [JsonProperty("LastVoucherDate")]
        public string LastVoucherDate { get; set; }

        [JsonProperty("CancelPolicies")]
        public List<BookingCancelPolicy> CancelPolicies { get; set; }

        [JsonProperty("NoOfRooms")]
        public int NoOfRooms { get; set; }

        [JsonProperty("BookingDate")]
        public string BookingDate { get; set; }

        [JsonProperty("SpecialRequest")]
        public string SpecialRequest { get; set; }

        [JsonProperty("IsDomestic")]
        public bool IsDomestic { get; set; }

        [JsonProperty("BookingAllowedForRoamer")]
        public bool BookingAllowedForRoamer { get; set; }
    }

    // ⚠️ NEW CLASS: Yeh 'Room' class se alag hai
    public class BookingDetailRoom
    {
        [JsonProperty("AdultCount")]
        public int AdultCount { get; set; }

        [JsonProperty("AvailabilityType")]
        public string AvailabilityType { get; set; }

        [JsonProperty("ChildCount")]
        public int ChildCount { get; set; }

        // ✅ RE-USED from BookRequest
        [JsonProperty("HotelPassenger")]
        public List<HotelPassenger> HotelPassenger { get; set; }

        [JsonProperty("RequireAllPaxDetails")]
        public bool RequireAllPaxDetails { get; set; }

        [JsonProperty("RoomId")]
        public int RoomId { get; set; }

        [JsonProperty("RoomStatus")]
        public int RoomStatus { get; set; }

        [JsonProperty("RoomIndex")]
        public int RoomIndex { get; set; }

        [JsonProperty("RoomTypeCode")]
        public string RoomTypeCode { get; set; }

        [JsonProperty("RoomDescription")]
        public string RoomDescription { get; set; }

        [JsonProperty("RoomTypeName")]
        public string RoomTypeName { get; set; }
        public string? VerifiedRoomName { get; set; }
        public string? VerifiedMealType { get; set; }

        [JsonProperty("RatePlanCode")]
        public string RatePlanCode { get; set; }

        [JsonProperty("RatePlan")]
        public int RatePlan { get; set; }

        // ⚠️ NEW CLASS: Yeh 'DayRate' class se alag hai
        [JsonProperty("DayRates")]
        public List<BookingDayRate> DayRates { get; set; }

        [JsonProperty("IsPerStay")]
        public bool IsPerStay { get; set; }

        [JsonProperty("PriceBreakUp")]
        public PriceBreakUp PriceBreakUp { get; set; }

        [JsonProperty("BaseCurrencyPrice")]
        public BaseCurrencyPrice BaseCurrencyPrice { get; set; }

        [JsonProperty("RoomPromotion")]
        public List<string> RoomPromotion { get; set; }

        [JsonProperty("Amenities")]
        public List<string> Amenities { get; set; }

        [JsonProperty("Amenity")]
        public List<string> Amenity { get; set; }

        [JsonProperty("SmokingPreference")]
        public string SmokingPreference { get; set; }

        [JsonProperty("BedTypes")]
        public List<string> BedTypes { get; set; } // Assuming string, it's empty in JSON

        // ✅ RE-USED from PreBook/Search
        [JsonProperty("Supplements")]
        [JsonConverter(typeof(BookingSupplementsConverter))]
        public List<List<Supplement>> Supplements { get; set; } = new();

        [JsonProperty("LastCancellationDate")]
        public string LastCancellationDate { get; set; }

        [JsonProperty("LastCancellationDeadline")]
        public string LastCancellationDeadline { get; set; }

        // ⚠️ NEW CLASS: Yeh 'CancelPolicy' class se alag hai
        [JsonProperty("CancelPolicies")]
        public List<BookingCancelPolicy> CancelPolicies { get; set; }

        [JsonProperty("LastVoucherDate")]
        public string LastVoucherDate { get; set; }

        [JsonProperty("CancellationPolicy")]
        public string CancellationPolicy { get; set; }

        [JsonProperty("Inclusion")]
        public string Inclusion { get; set; }
    }

    // ⚠️ NEW CLASS
    public class BookingDayRate
    {
        [JsonProperty("Amount")]
        public double Amount { get; set; }

        [JsonProperty("Date")]
        public string Date { get; set; }
    }

    // ⚠️ NEW CLASS
    public class PriceBreakUp
    {
        [JsonProperty("CurrencyCode")]
        public string CurrencyCode { get; set; }

        [JsonProperty("RoomRate")]
        public double RoomRate { get; set; }

        [JsonProperty("RoomTax")]
        public double RoomTax { get; set; }

        [JsonProperty("RoomExtraGuestCharges")]
        public double RoomExtraGuestCharges { get; set; }

        [JsonProperty("RoomChildCharges")]
        public double RoomChildCharges { get; set; }

        [JsonProperty("ServiceFee")]
        public double ServiceFee { get; set; }

        [JsonProperty("AgentCommission")]
        public double AgentCommission { get; set; }

        [JsonProperty("TaxBreakup")]
        public List<TaxBreakup> TaxBreakup { get; set; }
    }

    // ⚠️ NEW CLASS
    public class TaxBreakup
    {
        [JsonProperty("TaxType")]
        public string TaxType { get; set; }

        [JsonProperty("TaxAmount")]
        public double TaxAmount { get; set; }
    }

    // ⚠️ NEW CLASS
    public class BaseCurrencyPrice
    {
        [JsonProperty("CurrencyCode")]
        public string CurrencyCode { get; set; }

        [JsonProperty("RoomPrice")]
        public double RoomPrice { get; set; }

        [JsonProperty("Tax")]
        public double Tax { get; set; }

        [JsonProperty("ExtraGuestCharge")]
        public double ExtraGuestCharge { get; set; }

        [JsonProperty("ChildCharge")]
        public double ChildCharge { get; set; }

        [JsonProperty("OtherCharges")]
        public double OtherCharges { get; set; }

        [JsonProperty("Discount")]
        public double Discount { get; set; }

        [JsonProperty("PublishedPrice")]
        public double PublishedPrice { get; set; }

        [JsonProperty("PublishedPriceRoundedOff")]
        public int PublishedPriceRoundedOff { get; set; }

        [JsonProperty("OfferedPrice")]
        public double OfferedPrice { get; set; }

        [JsonProperty("OfferedPriceRoundedOff")]
        public int OfferedPriceRoundedOff { get; set; }

        [JsonProperty("AgentCommission")]
        public double AgentCommission { get; set; }

        [JsonProperty("AgentMarkUp")]
        public double AgentMarkUp { get; set; }

        [JsonProperty("ServiceTax")]
        public double ServiceTax { get; set; }

        [JsonProperty("TCS")]
        public double TCS { get; set; }

        [JsonProperty("TDS")]
        public double TDS { get; set; }

        [JsonProperty("ServiceCharge")]
        public double ServiceCharge { get; set; }

        [JsonProperty("TotalGSTAmount")]
        public double TotalGSTAmount { get; set; }
    }

    // ⚠️ NEW CLASS
    public class DayRateDetail
    {
        public decimal Amount { get; set; }
        public string Date { get; set; }
    }
    

    

    
    

    public class BookingCancelPolicy
    {
        [JsonProperty("Charge")]
        public double? Charge { get; set; }

        [JsonProperty("ChargeType")]
        public string? ChargeType { get; set; }

        [JsonProperty("Index")]
        public string? Index { get; set; }

        [JsonProperty("Currency")]
        public string Currency { get; set; }

        [JsonProperty("FromDate")]
        public string FromDate { get; set; }

        [JsonProperty("ToDate")]
        public string ToDate { get; set; }

        // Yeh pehle object mein nahi hai, isliye nullable
        [JsonProperty("CancellationCharge", NullValueHandling = NullValueHandling.Ignore)]
        public double? CancellationCharge { get; set; }
    }

    // ⚠️ NEW CLASS
    public class BookingHistory
    {
        [JsonProperty("BookingId")]
        public int BookingId { get; set; }

        [JsonProperty("CreatedBy")]
        public int CreatedBy { get; set; }

        [JsonProperty("CreatedByName")]
        public string CreatedByName { get; set; }

        [JsonProperty("CreatedOn")]
        public string CreatedOn { get; set; }

        [JsonProperty("EventCategory")]
        public int EventCategory { get; set; }

        [JsonProperty("LastModifiedBy")]
        public int LastModifiedBy { get; set; }

        [JsonProperty("LastModifiedByName")]
        public string LastModifiedByName { get; set; }

        [JsonProperty("LastModifiedOn")]
        public string LastModifiedOn { get; set; }

        [JsonProperty("Remarks")]
        public string Remarks { get; set; }
    }
}
