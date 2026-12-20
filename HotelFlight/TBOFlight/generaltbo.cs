using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Xml.Serialization;

namespace CommonTbo
{
    public class generaltbo
    {
        public class Error
        {
            public int ErrorCode { get; set; }
            public string ErrorMessage { get; set; }
        }

        public class RoomGuest
        {
            public int NoOfAdults { get; set; }
            public int NoOfChild { get; set; }
            public List<object> ChildAge { get; set; }
        }

        public class GST
        {
            public double CGSTAmount { get; set; }
            public int CGSTRate { get; set; }
            public double CessAmount { get; set; }
            public int CessRate { get; set; }
            public double IGSTAmount { get; set; }
            public int IGSTRate { get; set; }
            public double SGSTAmount { get; set; }
            public int SGSTRate { get; set; }
            public double TaxableAmount { get; set; }
        }

        public class Price
        {
            public string CurrencyCode { get; set; }
            public double RoomPrice { get; set; }
            public double Tax { get; set; }
            public double ExtraGuestCharge { get; set; }
            public double ChildCharge { get; set; }
            public double OtherCharges { get; set; }
            public double Discount { get; set; }
            public double PublishedPrice { get; set; }
            public int PublishedPriceRoundedOff { get; set; }
            public double OfferedPrice { get; set; }
            public int OfferedPriceRoundedOff { get; set; }
            public double AgentCommission { get; set; }
            public double AgentMarkUp { get; set; }
            public double ServiceTax { get; set; }
            public double TCS { get; set; }
            public double TDS { get; set; }
            public int ServiceCharge { get; set; }
            public double TotalGSTAmount { get; set; }
            public GST GST { get; set; }
        }

        public class SupplierHotelCode
        {
            public string CategoryId { get; set; }
            public int CategoryIndex { get; set; }
        }

        public class TripAdvisor
        {
            public double Rating { get; set; }
            public string ReviewURL { get; set; }
        }

        public class HotelResult
        {
            public bool IsHotDeal { get; set; }
            public int ResultIndex { get; set; }
            public string HotelCode { get; set; }
            public string HotelName { get; set; }
            public string HotelCategory { get; set; }
            public int StarRating { get; set; }
            public string HotelDescription { get; set; }
            public string HotelPromotion { get; set; }
            public string HotelPolicy { get; set; }
            public Price Price { get; set; }
            public string HotelPicture { get; set; }
            public string HotelAddress { get; set; }
            public string HotelContactNo { get; set; }
            public object HotelMap { get; set; }
            public string Latitude { get; set; }
            public string Longitude { get; set; }
            public object HotelLocation { get; set; }
            public object SupplierPrice { get; set; }
            public List<object> RoomDetails { get; set; }
            public bool? IsTBOMapped { get; set; }
            public List<SupplierHotelCode> SupplierHotelCodes { get; set; }
        }

        public class HotelSearchResult
        {
            public int ResponseStatus { get; set; }
            public Error Error { get; set; }
            public string TraceId { get; set; }
            public string CityId { get; set; }
            public string Remarks { get; set; }
            public string CheckInDate { get; set; }
            public string CheckOutDate { get; set; }
            public string PreferredCurrency { get; set; }
            public int NoOfRooms { get; set; }
            public List<RoomGuest> RoomGuests { get; set; }
            public List<HotelResult> HotelResults { get; set; }
        }

        public class HotelSearchObject
        {
            public HotelSearchResult HotelSearchResult { get; set; }
        }
        [XmlRoot(ElementName = "City")]
        public class TopDestinationRow
        {
            public string cityId { get; set; }
            public string cityName { get; set; }
            public string countryCode { get; set; }
            public string countryName { get; set; }
        }

        public class TopDestinationObject
        {
            public Error Error { get; set; }
            public int Status { get; set; }
            public string TopDestination { get; set; }
        }
        [XmlRoot(ElementName = "City")]
        public class CityRow
        {
            public string CityId { get; set; }
            public string IsActive { get; set; }
            public string CityName { get; set; }
            public string CountryCode { get; set; }
        }
        public class CityObject
        {
            public string DestinationCityList { get; set; }
            public Error Error { get; set; }
            public int Status { get; set; }
            public string TokenId { get; set; }
        }
        [XmlRoot(ElementName = "Country")]
        public class CountryRow
        {
            public string Code { get; set; }
            public string Name { get; set; }
        }

        public class AccountBalanceObject
        {
            public int AgencyType { get; set; }
            public float CashBalance { get; set; }
            public float CreditBalance { get; set; }
            public Error Error { get; set; }
            public int Status { get; set; }
        }
        public class CountryObject
        {
            public string CountryList { get; set; }
            public Error Error { get; set; }
            public int Status { get; set; }
        }
        public class RootObject : TBOFlight.TboResponseBase
        {
            public int AgencyType { get; set; }
            public decimal CashBalance { get; set; }
            public decimal CreditBalance { get; set; }
            public Error Error { get; set; }
            public int Status { get; set; }
        }
        public class ReturnMessage
        {
            public int StatusCode { get; set; }
            public DataTable Data { get; set; } = new();
        }
        public class ReturnMessageDataset
        {
            public int StatusCode { get; set; }
            public int ErrorCode { get; set; }
            public string? PNR { get; set; }
            public int BookingId { get; set; }

            public DataSet Data { get; set; } = new();
            public string? ErrorMessage { get; internal set; }
            public string? Message { get; set; }
            public bool IsPriceChanged { get; set; }
            public bool IsTimeChanged { get; set; }
            public string? FlightDetailChangeInfo { get; set; }
            public string? TraceId { get; set; }
            public string? RawResponseJson { get; set; }
            public object? Response { get; set; }
        }
        public class LogoutObject : TBOFlight.TboResponseBase
        {
            public Error Error { get; set; }
            public int Status { get; set; }
        }

        public class Member
        {
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Email { get; set; }
            public int MemberId { get; set; }
            public int AgencyId { get; set; }
            public string LoginName { get; set; }
            public string LoginDetails { get; set; }
            public bool isPrimaryAgent { get; set; }
        }

        public class AuthObject : TBOFlight.TboResponseBase
        {
            public int Status { get; set; }
            public string TokenId { get; set; }
            public Error Error { get; set; }
            public Member Member { get; set; }
        }

        //Hotel Info Results Start //

        public class Attraction
        {
            public string Key { get; set; }
            public string Value { get; set; }
        }

        public class HotelDetails
        {
            public string HotelCode { get; set; }
            public string HotelName { get; set; }
            public int StarRating { get; set; }
            public object HotelURL { get; set; }
            public string Description { get; set; }
            public List<Attraction> Attractions { get; set; }
            public List<string> HotelFacilities { get; set; }
            public string HotelPolicy { get; set; }
            public object SpecialInstructions { get; set; }
            public object HotelPicture { get; set; }
            public List<string> Images { get; set; }
            public string Address { get; set; }
            public string CountryName { get; set; }
            public string PinCode { get; set; }
            public string HotelContactNo { get; set; }
            public object FaxNumber { get; set; }
            public object Email { get; set; }
            public string Latitude { get; set; }
            public string Longitude { get; set; }
            public object RoomData { get; set; }
            public object RoomFacilities { get; set; }
            public object Services { get; set; }
        }

        public class HotelInfoResult
        {
            public int ResponseStatus { get; set; }
            public Error Error { get; set; }
            public string TraceId { get; set; }
            public HotelDetails HotelDetails { get; set; }
        }

        public class HotelInfoObject
        {
            public HotelInfoResult HotelInfoResult { get; set; }
        }
        //Hotel Info Results End //

        //GET HOTEL ROOM Start//

        public class DayRate
        {
            public double Amount { get; set; }
            public DateTime Date { get; set; }
        }
        public class BedTypes
        {
            public int BedTypeCode { get; set; }
            public string BedTypeDescription { get; set; }
        }

        public class CancellationPolicy
        {
            public double Charge { get; set; }
            public int ChargeType { get; set; }
            public string? Currency { get; set; }
            public DateTime FromDate { get; set; }
            public DateTime ToDate { get; set; }
            public bool? NoShowPolicy { get; set; }
        }

        public class HotelRoomsDetail
        {
            public int AdultCount { get; set; }
            public int ChildCount { get; set; }
            public List<HotelPassenger> HotelPassenger { get; set; }
            public bool RequireAllPaxDetails { get; set; }
            public int RoomId { get; set; }
            public int RoomStatus { get; set; }
            public int RoomIndex { get; set; }
            public string RoomTypeCode { get; set; }
            public string RoomTypeName { get; set; }
            public string RatePlanCode { get; set; }
            public int RatePlan { get; set; }
            public string RatePlanName { get; set; }
            public string InfoSource { get; set; }
            public string SequenceNo { get; set; }
            public List<DayRate> DayRates { get; set; }
            public object SupplierPrice { get; set; }
            public Price Price { get; set; }
            public string RoomPromotion { get; set; }
            public List<string> Amenities { get; set; }
            public List<object> Amenity { get; set; }
            public string SmokingPreference { get; set; }
            public List<BedTypes> BedTypes { get; set; }
            public List<object> HotelSupplements { get; set; }
            public DateTime LastCancellationDate { get; set; }
            public List<CancellationPolicy> CancellationPolicies { get; set; }
            public string CancellationPolicy { get; set; }
            public List<string> Inclusion { get; set; }
            public bool IsPassportMandatory { get; set; }
            public bool IsPANMandatory { get; set; }
        }

        public class RoomCombination
        {
            public List<int> RoomIndex { get; set; }
        }

        public class RoomCombinations
        {
            public string InfoSource { get; set; }
            public bool IsPolicyPerStay { get; set; }
            public List<RoomCombination> RoomCombination { get; set; }
        }

        public class RoomCombinationsArray
        {
            public string CategoryId { get; set; }
            public string InfoSource { get; set; }
            public bool IsPolicyPerStay { get; set; }
            public List<RoomCombination> RoomCombination { get; set; }
        }
        public class GetHotelRoomResult
        {
            public int ResponseStatus { get; set; }
            public Error Error { get; set; }
            public string TraceId { get; set; }
            public bool IsUnderCancellationAllowed { get; set; }
            public bool IsPolicyPerStay { get; set; }
            public List<HotelRoomsDetail> HotelRoomsDetails { get; set; }
            public List<RoomCombinationsArray> RoomCombinationsArray { get; set; }
        }


        public class GetHotelRoomObject
        {
            public GetHotelRoomResult GetHotelRoomResult { get; set; }
        }
        //GET HOTEL ROOM End//

        //GET HOTEL ROOM Block//
        public class BlockRoomResult
        {
            public string AvailabilityType { get; set; }
            public string TraceId { get; set; }
            public int ResponseStatus { get; set; }
            public Error Error { get; set; }
            public bool GSTAllowed { get; set; }
            public bool IsPriceChanged { get; set; }
            public bool IsPackageFare { get; set; }
            public bool IsPackageDetailsMandatory { get; set; }
            public bool IsCancellationPolicyChanged { get; set; }
            public bool IsHotelPolicyChanged { get; set; }
            public string HotelNorms { get; set; }
            public List<HotelRoomsDetail> HotelRoomsDetails { get; set; }
            public string HotelName { get; set; }
            public string AddressLine1 { get; set; }
            public string AddressLine2 { get; set; }
            public int StarRating { get; set; }
            public string HotelPolicyDetail { get; set; }
            public string Latitude { get; set; }
            public string Longitude { get; set; }
            public bool BookingAllowedForRoamer { get; set; }
        }

        public class BlockRoomObject
        {
            public BlockRoomResult BlockRoomResult { get; set; }
        }
        //GET HOTEL ROOM Block End//

        //GET HOTEL ROOM Book Start//
        public class BookResult
        {
            public bool VoucherStatus { get; set; }
            public int ResponseStatus { get; set; }
            public Error Error { get; set; }
            public string TraceId { get; set; }
            public int HotelBookingStatus { get; set; }
            public string ConfirmationNo { get; set; }
            public string BookingRefNo { get; set; }
            public int BookingId { get; set; }
            public bool IsPriceChanged { get; set; }
            public bool IsCancellationPolicyChanged { get; set; }
            public List<HotelRoomsDetail> HotelRoomsDetails { get; set; }
            public string HotelPolicyDetail { get; set; }
            public object IntHotelPassportDetails { get; set; }
            public int InvoiceAmount { get; set; }
            public DateTime InvoiceCreatedOn { get; set; }
            public string InvoiceNumber { get; set; }
            public object HotelConfirmationNo { get; set; }
            public string HotelName { get; set; }
            public int StarRating { get; set; }
            public string AddressLine1 { get; set; }
            public string AddressLine2 { get; set; }
            public string CountryCode { get; set; }
            public string Latitude { get; set; }
            public string Longitude { get; set; }
            public string City { get; set; }
            public DateTime CheckInDate { get; set; }
            public DateTime InitialCheckInDate { get; set; }
            public DateTime CheckOutDate { get; set; }
            public DateTime InitialCheckOutDate { get; set; }
            public DateTime LastCancellationDate { get; set; }
            public int NoOfRooms { get; set; }
            public DateTime BookingDate { get; set; }
            public string SpecialRequest { get; set; }
            public bool IsDomestic { get; set; }
            public bool BookingAllowedForRoamer { get; set; }
        }

        public class HotelRoomBookObject
        {
            public BookResult BookResult { get; set; }
        }
        //GET HOTEL ROOM Book End//

        //Generate Voucher Start//
        public class GenerateVoucherResult
        {
            public bool VoucherStatus { get; set; }
            public int ResponseStatus { get; set; }
            public Error Error { get; set; }
            public string TraceId { get; set; }
            public int Status { get; set; }
            public string HotelBookingStatus { get; set; }
            public string InvoiceNumber { get; set; }
            public string ConfirmationNo { get; set; }
            public string BookingRefNo { get; set; }
            public int BookingId { get; set; }
        }

        public class GenerateVoucherResultObject
        {
            public GenerateVoucherResult GenerateVoucherResult { get; set; }
        }

        //Generate Voucher End//


        //Start Get Booking Details
        public class HotelPassenger
        {
            public int Age { get; set; }
            public string Email { get; set; }
            public string FirstName { get; set; }
            public object GSTCompanyAddress { get; set; }
            public object GSTCompanyContactNumber { get; set; }
            public object GSTCompanyEmail { get; set; }
            public object GSTCompanyName { get; set; }
            public object GSTNumber { get; set; }
            public string LastName { get; set; }
            public bool LeadPassenger { get; set; }
            public string MiddleName { get; set; }
            public object PassportExpDate { get; set; }
            public object PassportIssueDate { get; set; }
            public object PassportNo { get; set; }
            public int PaxId { get; set; }
            public int PaxType { get; set; }
            public string Phoneno { get; set; }
            public string Title { get; set; }
        }

        public class GetBookingDetailResult
        {
            public bool VoucherStatus { get; set; }
            public int ResponseStatus { get; set; }
            public Error Error { get; set; }
            public string TraceId { get; set; }
            public int Status { get; set; }
            public string HotelBookingStatus { get; set; }
            public string ConfirmationNo { get; set; }
            public string BookingRefNo { get; set; }
            public int BookingId { get; set; }
            public bool IsPriceChanged { get; set; }
            public bool IsCancellationPolicyChanged { get; set; }
            public List<HotelRoomsDetail> HotelRoomsDetails { get; set; }
            public string HotelPolicyDetail { get; set; }
            public object IntHotelPassportDetails { get; set; }
            public int InvoiceAmount { get; set; }
            public DateTime InvoiceCreatedOn { get; set; }
            public string InvoiceNo { get; set; }
            public object HotelConfirmationNo { get; set; }
            public string HotelName { get; set; }
            public int StarRating { get; set; }
            public string AddressLine1 { get; set; }
            public string AddressLine2 { get; set; }
            public string CountryCode { get; set; }
            public string Latitude { get; set; }
            public string Longitude { get; set; }
            public string City { get; set; }
            public DateTime CheckInDate { get; set; }
            public DateTime InitialCheckInDate { get; set; }
            public DateTime CheckOutDate { get; set; }
            public DateTime InitialCheckOutDate { get; set; }
            public DateTime LastCancellationDate { get; set; }
            public int NoOfRooms { get; set; }
            public DateTime BookingDate { get; set; }
            public string SpecialRequest { get; set; }
            public bool IsDomestic { get; set; }
            public bool BookingAllowedForRoamer { get; set; }
        }
        public class GetBookingDetailResultObject
        {
            public GetBookingDetailResult GetBookingDetailResult { get; set; }
        }
        //Get Booking Details End//

        //Change Request/ Cancel Request//
        public class CancellationChargeBreakUp
        {
            public double CancellationFees { get; set; }
            public double CancellationServiceCharge { get; set; }
        }

        public class HotelChangeRequestResult
        {
            public bool B2B2BStatus { get; set; }
            public CancellationChargeBreakUp CancellationChargeBreakUp { get; set; }
            public double TotalServiceCharge { get; set; }
            public int ResponseStatus { get; set; }
            public Error Error { get; set; }
            public string TraceId { get; set; }
            public int ChangeRequestId { get; set; }
            public double RefundedAmount { get; set; }
            public double TotalPrice { get; set; }
            public double CancellationCharge { get; set; }
            public int ChangeRequestStatus { get; set; }
            public string CreditNoteNo { get; set; }
            public DateTime CreditNoteCreatedOn { get; set; }
            public double TotalGSTAmount { get; set; }
            public GST GST { get; set; }
        }

        public class HotelChangeRequestResultObjectObject
        {
            public HotelChangeRequestResult HotelChangeRequestResult { get; set; }
        }
        //Change Request/ Cancel Request End//
        //Change Status Start//



        public class HotelChangeRequestStatusResult
        {
            public bool B2B2BStatus { get; set; }
            public CancellationChargeBreakUp CancellationChargeBreakUp { get; set; }
            public double TotalServiceCharge { get; set; }
            public int ResponseStatus { get; set; }
            public Error Error { get; set; }
            public string TraceId { get; set; }
            public int ChangeRequestId { get; set; }
            public double RefundedAmount { get; set; }
            public double TotalPrice { get; set; }
            public double CancellationCharge { get; set; }
            public int ChangeRequestStatus { get; set; }
            public string CreditNoteNo { get; set; }
            public DateTime CreditNoteCreatedOn { get; set; }
            public double TotalGSTAmount { get; set; }
            public GST GST { get; set; }
        }

        public class HotelChangeRequestStatusResultObject
        {
            public HotelChangeRequestStatusResult HotelChangeRequestStatusResult { get; set; }
        }


        //===============Flight Search ----------------------//
        public class FareRules
        {

            public string Origin { get; set; }
            public string Destination { get; set; }
            public string Airline { get; set; }
            public string FareBasisCode { get; set; }
            public string FareRuleDetail { get; set; }
            public string FareRestriction { get; set; }
        }
        public class Airport
        {
            public string AirportCode { get; set; }
            public string AirportName { get; set; }
            public string Terminal { get; set; }
            public string? CityCode { get; set; }
            public string? CityName { get; set; }
            public string? CountryCode { get; set; }
            public string? CountryName { get; set; }
        }
        public class Destination
        {

            public Airport Airport { get; set; }
            public string ArrTime { get; set; }
        }
        public class Origin
        {

            public Airport Airport { get; set; }
            public string DepTime { get; set; }
        }
        public class Airline
        {

            public string AirlineCode { get; set; }
            public string AirlineName { get; set; }
            public string FlightNumber { get; set; }
            public string FareClass { get; set; }
            public string OperatingCarrier { get; set; }
        }
        public class Segments
        {

            public string Baggage { get; set; }
            public string CabinBaggage { get; set; }
            public int TripIndicator { get; set; }
            public int SegmentIndicator { get; set; }
            public double Tax { get; set; }
            public double YQTax { get; set; }
            public double AdditionalTxnFeeOfrd { get; set; }
            public double PGCharge { get; set; }
            public Airline Airline { get; set; }
            public int NoOfSeatAvailable { get; set; }
            public Origin Origin { get; set; }
            public Destination Destination { get; set; }
            public int AccumulatedDuration { get; set; }
            public int Duration { get; set; }
            public int GroundTime { get; set; }
            public int Mile { get; set; }
            public Boolean StopOver { get; set; }
            public string StopPoint { get; set; }
            public string StopPointArrivalTime { get; set; }
            public string StopPointDepartureTime { get; set; }
            public string Craft { get; set; }
            public string Remark { get; set; }
            public Boolean IsETicketEligible { get; set; }
            public string FlightStatus { get; set; }
            public string Status { get; set; }
        }

        public class FareSSR
        {
            public string AirlineCode { get; set; }
            public string FlightNumber { get; set; }
            public string CraftType { get; set; }
            public string Origin { get; set; }
            public string Destination { get; set; }
            public int AvailablityType { get; set; }
            public int Description { get; set; }
            public string Code { get; set; }
            public string RowNo { get; set; }
            public string SeatNo { get; set; }
            public int SeatType { get; set; }
            public int SeatWayType { get; set; }
            public int Compartment { get; set; }
            public int Deck { get; set; }
            public string Currency { get; set; }
            public double Price { get; set; }
        }


        public class FareBreakdown
        {

            public string Currency { get; set; }
            public int PassengerType { get; set; }
            public int PassengerCount { get; set; }
            public double BaseFare { get; set; }
            public double Tax { get; set; }
            public double TransactionFee { get; set; }
            public double AirTransFee { get; set; }
            public double YQTax { get; set; }
            public double AdditionalTxnFeeOfrd { get; set; }
            public double AdditionalTxnFeePub { get; set; }
            public double PGCharge { get; set; }
            public object? OtherCharges { get; set; }
            public object? Discount { get; set; }
            public object? PublishedFare { get; set; }
            public object? OfferedFare { get; set; }
            public object? TdsOnCommission { get; set; }
            public object? TdsOnPLB { get; set; }
            public object? TdsOnIncentive { get; set; }
            public object? ServiceFee { get; set; }
        }
        public class TaxBreakup
        {

            public string? key { get; set; }
            public double value { get; set; }

        }
        public class ChargeBU
        {
            public string? key { get; set; }
            public double value { get; set; }
        }
        public class Fare
        {
            public string? Currency { get; set; }
            public double BaseFare { get; set; }
            public double Tax { get; set; }
            public double TransactionFee { get; set; }
            public double AirTransFee { get; set; }
            public List<TaxBreakup> TaxBreakup { get; set; } = new();
            public double YQTax { get; set; }
            public double AdditionalTxnFeeOfrd { get; set; }
            public double AdditionalTxnFeePub { get; set; }
            public double PGCharge { get; set; }
            public double OtherCharges { get; set; }
            public List<ChargeBU> ChargeBU { get; set; } = new();
            public double Discount { get; set; }
            public double PublishedFare { get; set; }
            public double CommissionEarned { get; set; }
            public double PLBEarned { get; set; }
            public double IncentiveEarned { get; set; }
            public double OfferedFare { get; set; }
            public double TdsOnCommission { get; set; }
            public double TdsOnPLB { get; set; }
            public double TdsOnIncentive { get; set; }
            public double ServiceFee { get; set; }
            public double TotalBaggageCharges { get; set; }
            public double TotalMealCharges { get; set; }
            public double TotalSeatCharges { get; set; }
            public double TotalSpecialServiceCharges { get; set; }

        }

        public class Results
        {
            public string? ResultIndex { get; set; }
            public int Source { get; set; }
            public Boolean IsLCC { get; set; }
            public Boolean IsRefundable { get; set; }
            public Boolean GSTAllowed { get; set; }
            public Boolean IsGSTMandatory { get; set; }
            public bool IsHoldAllowed { get; set; }
            public string? AirlineRemark { get; set; }
            public Fare? Fare { get; set; }
            public List<FareBreakdown> FareBreakdown { get; set; } = new();
            public List<List<Segments>> Segments { get; set; } = new();
            public List<List<FareSSR>> FareSSR { get; set; } = new();
            public string? LastTicketDate { get; set; }
            public string? TicketAdvisory { get; set; }
            public List<FareRule> FareRules { get; set; } = new();
            public string? AirlineCode { get; set; }
            public string? FlightNumber { get; set; }
            public string? ValidatingAirline { get; set; }
            public string? AirlineName { get; set; }
            public bool? IsPriceChanged { get; set; }
            public bool? IsTimeChanged { get; set; }
            public string? FlightDetailChangeInfo { get; set; }
            public bool? IsPanRequiredAtBook { get; set; }
            public bool? IsPanRequiredAtTicket { get; set; }
            public bool? IsPassportRequiredAtBook { get; set; }
            public bool? IsPassportRequiredAtTicket { get; set; }
            public bool? IsPassportFullDetailRequiredAtBook { get; set; }
            public bool? IsGSTMandatoryAtBook { get; set; }
            public bool? IsSeatMandatory { get; set; }
            public bool? IsMealMandatory { get; set; }
        }
        public class Response
        {
            public int ResponseStatus { get; set; }
            public Error? Error { get; set; }
            public string? TraceId { get; set; }
            public string? Origin { get; set; }
            public string? Destination { get; set; }
            public bool IsPriceChanged { get; set; }
            public bool IsTimeChanged { get; set; }
            public string? FlightDetailChangeInfo { get; set; }
            public List<FareRule> FareRules { get; set; } = new();
            public List<FareSSR> FareSSR { get; set; } = new();
            public List<List<Results>> Results { get; set; } = new();
            public List<Results> FareQuoteResults { get; set; } = new();
            //Search Calendar Fare
            public List<SearchResults> SearchResults { get; set; } = new();
            public List<List<MealDynamic>> MealDynamic { get; set; } = new();
            public List<List<Baggage>> Baggage { get; set; } = new();
            //GetBooking details
            public FlightItinerary? FlightItinerary { get; set; }

            public static void Redirect(string vgoto)
            {
                throw new NotImplementedException();
            }
        }

        public class FlightSearchObject
        {
            public object responseModel;

            public Response? Response { get; set; }
            
        }


        //Get Calendar fare

        public class SearchResults
        {
            public string AirlineCode { get; set; }
            public string AirlineName { get; set; }
            public DateTime DepartureDate { get; set; }
            public bool IsLowestFareOfMonth { get; set; }
            public double Fare { get; set; }
            public double BaseFare { get; set; }
            public double Tax { get; set; }
            public double OtherCharges { get; set; }
            public double FuelSurcharge { get; set; }
        }



        public class GetCaledarFareObject
        {
            public Response? Response { get; set; }
        }

        //Fare Rule
        public class FareRule
        {

            public string Origin { get; set; }
            public string Destination { get; set; }
            public string Airline { get; set; }
            public string FareBasisCode { get; set; }
            public string FareRuleDetail { get; set; }
            public object FareRestriction { get; set; }
        }

        public class FareRuleResponse
        {
            public Error? Error { get; set; }
            public List<FareRule> FareRules { get; set; } = new();
            public int ResponseStatus { get; set; }
            public string TraceId { get; set; }
        }

        public class FareRulesObject
        {
            public Response Response { get; set; }
        }

        //Get Fare Quote

        public class FareQuoteResponse : TBOFlight.TboResponseBase
        {
            public Error? Error { get; set; }
            public bool IsPriceChanged { get; set; }
            public int ResponseStatus { get; set; }
            public Results? Results { get; set; }
            public string? TraceId { get; set; }
            public List<FlightObject.FareBreakdown> Response { get; set; } = new();
            public int? ErrorCode { get; set; }
            public bool? IsPanRequiredAtBook { get; set; }
            public bool? IsPanRequiredAtTicket { get; set; }
            public bool? IsPassportRequiredAtBook { get; set; }
            public bool? IsPassportRequiredAtTicket { get; set; }
            public bool? IsPassportFullDetailRequiredAtBook { get; set; }
            public bool? IsGSTMandatory { get; set; }
            public bool? IsSeatMandatory { get; set; }
            public bool? IsMealMandatory { get; set; }

        }
        public class FareQuoteObject : TBOFlight.TboResponseBase
        {
            public FareQuoteResponse? Response { get; set; }
        }


        //FLIGHT SSR IF True 
        public class Seat
        {
            public string AirlineCode { get; set; }
            public string FlightNumber { get; set; }
            public string CraftType { get; set; }
            public string Origin { get; set; }
            public string Destination { get; set; }
            public int AvailablityType { get; set; }
            public int Description { get; set; }
            public string Code { get; set; }
            public string RowNo { get; set; }
            public string SeatNo { get; set; }
            public int SeatType { get; set; }
            public int SeatWayType { get; set; }
            public int Compartment { get; set; }
            public int Deck { get; set; }
            public string Currency { get; set; }
            public double Price { get; set; }
        }

        public class RowSeat
        {
            public List<Seat> Seats { get; set; }
        }

        public class SegmentSeat
        {
            public List<RowSeat> RowSeats { get; set; }
        }

        public class SeatDynamic
        {
            public List<SegmentSeat> SegmentSeat { get; set; }
        }

        public class MealDynamic
        {
            public string AirlineCode { get; set; }
            public string FlightNumber { get; set; }
            public string WayType { get; set; }
            public string Code { get; set; }
            public string Description { get; set; }
            public string AirlineDescription { get; set; }
            public string Quantity { get; set; }
            public double Price { get; set; }
            public string Currency { get; set; }
            public string Origin { get; set; }
            public string Destination { get; set; }
        }

        public class Baggage
        {
            public string AirlineCode { get; set; }
            public string FlightNumber { get; set; }
            public string WayType { get; set; }
            public string Code { get; set; }
            public string Description { get; set; }
            public string Weight { get; set; }
            public string Currency { get; set; }
            public double Price { get; set; }
            public string Origin { get; set; }
            public string Destination { get; set; }
        }


        public class FlightSSRTrueResponse
        {
            public int ResponseStatus { get; set; }
            public Error Error { get; set; }
            public string TraceId { get; set; }
            public List<SeatDynamic> SeatDynamic { get; set; }
            public List<List<MealDynamic>> MealDynamic { get; set; }
            public List<List<Baggage>> Baggage { get; set; }
            public List<Meal> Meal { get; set; }
            public List<SeatPreference> SeatPreference { get; set; }
        }

        public class FlightSSRTrueObject
        {
            public FlightSSRTrueResponse Response { get; set; }
        }

        //FLIGHT SSR IF False 

        public class Meal
        {
            public string ResultIndex { get; set; }
            public string Code { get; set; }
            public string Description { get; set; }
        }

        public class SeatPreference
        {
            public string ResultIndex { get; set; }
            public string Code { get; set; }
            public string Description { get; set; }
        }


        public class FlightSSRFalseResponse
        {
            public List<Meal> Meal { get; set; }
            public List<SeatPreference> SeatPreference { get; set; }
            public int ResponseStatus { get; set; }
            public Error Error { get; set; }
            public string TraceId { get; set; }
            public List<SeatDynamic> SeatDynamic { get; set; }
            public List<List<MealDynamic>> MealDynamic { get; set; }
            public List<List<Baggage>> Baggage { get; set; }
        }

        public class FlightSSRFalseObject
        {
            public FlightSSRFalseResponse Response { get; set; }
        }

        //Flight Booking
        public class TaxBreakup2
        {
            public string key { get; set; }
            public double value { get; set; }
        }

        public class ChargeBU2
        {
            public string key { get; set; }
            public double value { get; set; }
        }

        public class Fare2
        {
            public string Currency { get; set; }
            public double BaseFare { get; set; }
            public double Tax { get; set; }
            public List<TaxBreakup2> TaxBreakup { get; set; }
            public double YQTax { get; set; }
            public double AdditionalTxnFeeOfrd { get; set; }
            public double AdditionalTxnFeePub { get; set; }
            public double PGCharge { get; set; }
            public double OtherCharges { get; set; }
            public List<ChargeBU2> ChargeBU { get; set; }
            public double Discount { get; set; }
            public double PublishedFare { get; set; }
            public double CommissionEarned { get; set; }
            public double PLBEarned { get; set; }
            public double IncentiveEarned { get; set; }
            public double OfferedFare { get; set; }
            public double TdsOnCommission { get; set; }
            public double TdsOnPLB { get; set; }
            public double TdsOnIncentive { get; set; }
            public double ServiceFee { get; set; }
            public double TotalBaggageCharges { get; set; }
            public double TotalMealCharges { get; set; }
            public double TotalSeatCharges { get; set; }
            public double TotalSpecialServiceCharges { get; set; }
        }
        public class Airport2
        {
            public string AirportCode { get; set; }
            public string AirportName { get; set; }
            public string Terminal { get; set; }
            public string CityCode { get; set; }
            public string CityName { get; set; }
            public string CountryCode { get; set; }
            public string CountryName { get; set; }
        }


        public class Passenger
        {
            public int PaxId { get; set; }
            public string Title { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public int PaxType { get; set; }
            public string DateOfBirth { get; set; }
            public int Gender { get; set; }
            public string PassportNo { get; set; }
            public string PassportExpiry { get; set; }
            public string AddressLine1 { get; set; }
            public string AddressLine2 { get; set; }
            public Fare2 Fare { get; set; }
            public string City { get; set; }
            public string CountryCode { get; set; }
            public string CountryName { get; set; }
            public string Nationality { get; set; }
            public string ContactNo { get; set; }
            public string Email { get; set; }
            public bool IsLeadPax { get; set; }
            public object FFAirlineCode { get; set; }
            public string FFNumber { get; set; }
            public List<Baggage> Baggage { get; set; }
            public List<MealDynamic> MealDynamic { get; set; }
            public Ticket Ticket { get; set; }
            public string GSTCompanyAddress { get; set; }
            public string GSTCompanyContactNumber { get; set; }
            public string GSTCompanyEmail { get; set; }
            public string GSTCompanyName { get; set; }
            public string GSTNumber { get; set; }
            public List<Ssr> Ssr { get; set; }
            public List<SegmentAdditionalInfo> SegmentAdditionalInfo { get; set; }
        }
        public class Segment
        {
            public object Baggage { get; set; }
            public object CabinBaggage { get; set; }
            public int TripIndicator { get; set; }
            public int SegmentIndicator { get; set; }
            public Airline Airline { get; set; }
            public string AirlinePNR { get; set; }
            public Origin Origin { get; set; }
            public Destination Destination { get; set; }
            public int Duration { get; set; }
            public int GroundTime { get; set; }
            public int Mile { get; set; }
            public bool StopOver { get; set; }
            public string StopPoint { get; set; }
            public object StopPointArrivalTime { get; set; }
            public object StopPointDepartureTime { get; set; }
            public string Craft { get; set; }
            public object Remark { get; set; }
            public bool IsETicketEligible { get; set; }
            public string FlightStatus { get; set; }
            public string Status { get; set; }
            public int? AccumulatedDuration { get; set; }
        }
        public class Invoice
        {
            public DateTime InvoiceCreatedOn { get; set; }
            public int InvoiceId { get; set; }
            public string InvoiceNo { get; set; }
            public double InvoiceAmount { get; set; }
            public string Remarks { get; set; }
            public int InvoiceStatus { get; set; }
        }

        public class FlightItinerary
        {
            public string IssuancePcc { get; set; }
            public int TripIndicator { get; set; }
            public bool BookingAllowedForRoamer { get; set; }
            public int BookingId { get; set; }
            public bool IsCouponAppilcable { get; set; }
            public bool IsManual { get; set; }
            public string PNR { get; set; }
            public bool IsDomestic { get; set; }
            public int Source { get; set; }
            public string Origin { get; set; }
            public string Destination { get; set; }
            public string AirlineCode { get; set; }
            public DateTime LastTicketDate { get; set; }
            public string ValidatingAirlineCode { get; set; }
            public string AirlineRemark { get; set; }
            public string AirlineTollFreeNo { get; set; }
            public bool IsLCC { get; set; }
            public bool NonRefundable { get; set; }
            public string FareType { get; set; }
            public object CreditNoteNo { get; set; }
            public Fare Fare { get; set; }
            public object CreditNoteCreatedOn { get; set; }
            public List<Passenger> Passenger { get; set; }
            public object CancellationCharges { get; set; }
            public List<Segment> Segments { get; set; }
            public List<FareRule> FareRules { get; set; }
            public int Status { get; set; }
            public List<Invoice> Invoice { get; set; }
            public double InvoiceAmount { get; set; }
            public string InvoiceNo { get; set; }
            public int InvoiceStatus { get; set; }
            public DateTime InvoiceCreatedOn { get; set; }
            public string Remarks { get; set; }
        }

        public class FlightBookResponse2
        {
            public string PNR { get; set; }
            public int BookingId { get; set; }
            public bool SSRDenied { get; set; }
            public object SSRMessage { get; set; }
            public int Status { get; set; }
            public bool IsPriceChanged { get; set; }
            public bool IsTimeChanged { get; set; }
            public FlightItinerary FlightItinerary { get; set; }
        }

        public class FlightBookResponse
        {
            public Error Error { get; set; }
            public string TraceId { get; set; }
            public int ResponseStatus { get; set; }
            public FlightBookResponse2 Response { get; set; }
        }

        public class FlightBookObject
        {
            public FlightBookResponse Response { get; set; }
        }

        //Flight Booking Detials


        public class BookingDetailsResponse
        {
            public Error Error { get; set; }
            public int ResponseStatus { get; set; }
            public string TraceId { get; set; }
            public FlightItinerary FlightItinerary { get; set; }
        }

        public class BookingDetailsObject
        {
            public BookingDetailsResponse Response { get; set; }
        }

        // Flight Ticket
        public class SegmentAdditionalInfo
        {
            public string FareBasis { get; set; }
            public string NVA { get; set; }
            public string NVB { get; set; }
            public string Baggage { get; set; }
            public string Meal { get; set; }
            public string Seat { get; set; }
            public string SpecialService { get; set; }
        }

        public class Ssr
        {
            public string Detail { get; set; }
            public string SsrCode { get; set; }
            public string SsrStatus { get; set; }
            public string Status { get; set; }

        }
        public class Ticket
        {
            public int TicketId { get; set; }
            public string TicketNumber { get; set; }
            public DateTime IssueDate { get; set; }
            public string ValidatingAirline { get; set; }
            public string Remarks { get; set; }
            public string ServiceFeeDisplayType { get; set; }
            public string Status { get; set; }
            public string ConjunctionNumber { get; set; }
            public string TicketType { get; set; }
        }
        public class FlightTicketResponse2
        {
            public string PNR { get; set; }
            public int BookingId { get; set; }
            public bool SSRDenied { get; set; }
            public object SSRMessage { get; set; }
            public int Status { get; set; }
            public bool IsPriceChanged { get; set; }
            public bool IsTimeChanged { get; set; }
            public FlightItinerary FlightItinerary { get; set; }
            public string Message { get; set; }
            public int TicketStatus { get; set; }
        }
        public class FlightTicketResponse
        {
            public bool B2B2BStatus { get; set; }
            public Error Error { get; set; }
            public int ResponseStatus { get; set; }
            public string TraceId { get; set; }
            public FlightTicketResponse2 Response { get; set; }
        }

        public class FlightReleasePNRRequestResponse
        {

            public Error Error { get; set; }
            public int ResponseStatus { get; set; }
            public string TraceId { get; set; }

        }
        public class TicketCRInfo
        {
            public int ChangeRequestId { get; set; }
            public int TicketId { get; set; }
            public int Status { get; set; }
            public string Remarks { get; set; }
            public int ChangeRequestStatus { get; set; }
        }

        public class FlightSendChangeRequestResponse
        {

            public bool B2B2BStatus { get; set; }
            public List<TicketCRInfo> TicketCRInfo { get; set; }
            public int ResponseStatus { get; set; }
            public string TraceId { get; set; }


        }


        public class FlightTicketObject
        {
            public FlightTicketResponse Response { get; set; }
        }

        public class FlightReleasePNRRequestObject
        {
            public FlightReleasePNRRequestResponse Response { get; set; }
        }

        public class FlightSendChangeRequestObject
        {
            public FlightSendChangeRequestResponse Response { get; set; }
        }

        public class GetChangeRequestStatusObject
        {
            public FlightBookResponse Response { get; set; }
        }
        public class GetFlightChangeRequestStatusObject
        {
            public FlightRefunfStatus Response { get; set; }
        }
        public class FlightRefunfStatus
        {
            public int ResponseStatus { get; set; }
            public Error Error { get; set; }
            public string TraceId { get; set; }
            public int ChangeRequestId { get; set; }
            public double RefundedAmount { get; set; }
            public double CancellationCharge { get; set; }
            public double ServiceTaxOnRAF { get; set; }
            public int ChangeRequestStatus { get; set; }
        }

    }

}
