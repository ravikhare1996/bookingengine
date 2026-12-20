using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FlightObject
{
    public class FlightBookRequest
    {
        public string? ResultIndex { get; set; }
        public string? OnwardResultIndex { get; set; }
        public string? ReturnResultIndex { get; set; }

        [Required(ErrorMessage = "Passengers list is required.")]
        public List<Passenger> Passengers { get; set; } = new List<Passenger>();

        public string? EndUserIp { get; set; }

        [Required(ErrorMessage = "TokenId is required.")]
        public string? TokenId { get; set; }

        [Required(ErrorMessage = "TraceId is required.")]
        public string? TraceId { get; set; }

        public bool IsLCC { get; set; }
        public bool IsSpecialReturn { get; set; }

        // --- ADDED: Required for TBO Flow & Validation Logic ---
        public bool IsPriceChangedAccepted { get; set; }
        public bool IsPriceChangeAccepted { get; set; }
        public bool IsTimeChangedAccepted { get; set; }
        public bool OnwardIsPriceChangedAccepted { get; set; }
        public bool ReturnIsPriceChangedAccepted { get; set; }
        public bool OnwardIsTimeChangedAccepted { get; set; }
        public bool ReturnIsTimeChangedAccepted { get; set; }
        public string? AirlineCode { get; set; }
        public string? Source { get; set; }
        public string? DestinationAirportCode { get; set; }
        public bool IsInternational { get; set; }
        public GstDetails? GST { get; set; }
    }

    public sealed class GstDetails
    {
        public string? GSTCompanyName { get; set; }
        public string? GSTCompanyAddress { get; set; }
        public string? GSTCompanyContactNumber { get; set; }
        public string? GSTCompanyEmail { get; set; }
        public string? GSTCompanyContactEmail { get; set; }
        private string? _gstNumber;
        public string? GSTNumber
        {
            get => _gstNumber;
            set => _gstNumber = value?.Trim().ToUpperInvariant();
        }
    }

    // --- ADDED: Mandatory for Child / Infant bookings per docs ---
    public class GuardianDetails
    {
        public string? Title { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? PAN { get; set; }
        public string? PassportNo { get; set; }
        public DateTime? PassportIssueDate { get; set; }
        public DateTime? PassportExpiry { get; set; }
        public string? PassportIssueCountryCode { get; set; }
    }

    public class Passenger
    {
        // --------------------------------------------------------
        // ALWAYS REQUIRED FIELDS
        // --------------------------------------------------------
        [Required(ErrorMessage = "Title is required.")]
        public string? Title { get; set; }

        [Required(ErrorMessage = "FirstName is required.")]
        public string? FirstName { get; set; }

        public string? Middlename { get; set; } // optional

        [Required(ErrorMessage = "LastName is required.")]
        public string? LastName { get; set; }

        [Required(ErrorMessage = "PaxType (1=Adult, 2=Child, 3=Infant) is required.")]
        public int PaxType { get; set; }

        // Required for Child/Infant and for airline-specific Adult rules.
        // It is intentionally nullable because Adult DOB is not universal.
        public DateTime? DateOfBirth { get; set; }

        [Required(ErrorMessage = "Gender (1=Male, 2=Female) is required.")]
        public int Gender { get; set; }

        [Required(ErrorMessage = "ContactNo is required.")] // Docs: "Phone Number is mandatory in all type of journeys"
        public string? ContactNo { get; set; }

        public bool IsLeadPax { get; set; }
        public Fare Fare { get; set; } = new Fare();


        // --------------------------------------------------------
        // CONDITIONAL FIELDS (Removed [Required] attributes)
        // These will be validated via custom logic based on FareQuote
        // --------------------------------------------------------

        // PAN & Passport
        public string? PAN { get; set; } // ADDED
        public string? PassportNo { get; set; }
        public DateTime? PassportIssueDate { get; set; }
        public DateTime? PassportExpiry { get; set; }
        public string? PassportIssueCountryCode { get; set; } // ADDED

        public GuardianDetails? GuardianDetails { get; set; } // ADDED

        // Address & LCC Specifics
        public string? AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public string? City { get; set; }
        public string? CountryCode { get; set; }
        public string? CountryName { get; set; } // ADDED: Mandatory for AirAsia
        public string? Nationality { get; set; }
        public string? CellCountryCode { get; set; }
        public string? Email { get; set; }

        // Frequent Flyer
        public string? FFAirlineCode { get; set; }
        public string? FFNumber { get; set; }

        // GST Details
        public string? GSTCompanyAddress { get; set; }
        public string? GSTCompanyContactNumber { get; set; }
        public string? GSTCompanyName { get; set; }
        private string? _gstNumber;
        public string? GSTNumber
        {
            get => _gstNumber;
            set => _gstNumber = value?.Trim().ToUpperInvariant();
        }
        public string? GSTCompanyEmail { get; set; }

        // SSR (Baggage, Meals, Seats)
        public object? Baggage { get; set; }
        public object? MealDynamic { get; set; }
        public object? SeatDynamic { get; set; }
        public object? Meal { get; set; }
        public object? Seat { get; set; }
    }

    public class Fare
    {
        public string? Currency { get; set; }
        public double BaseFare { get; set; }
        public double Tax { get; set; }
        public double TransactionFee { get; set; }
        public double AirTransFee { get; set; }
        public double YQTax { get; set; }
        public double AdditionalTxnFeePub { get; set; }
        public double AdditionalTxnFeeOfrd { get; set; }
        public double PGCharge { get; set; }
        public double OtherCharges { get; set; }
        public List<ChargeBreakdown> ChargeBU { get; set; } = new();
        public double Discount { get; set; }
        public double PublishedFare { get; set; }
        public double OfferedFare { get; set; }
        public double TdsOnCommission { get; set; }
        public double TdsOnPLB { get; set; }
        public double TdsOnIncentive { get; set; }
        public double ServiceFee { get; set; }
    }

    public sealed class ChargeBreakdown
    {
        public string? Key { get; set; }
        public double Value { get; set; }
    }

    public sealed class FlexibleStringJsonConverter : JsonConverter<string?>
    {
        public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            return reader.TokenType switch
            {
                JsonTokenType.Null => null,
                JsonTokenType.String => reader.GetString(),
                JsonTokenType.Number => reader.GetDecimal().ToString(CultureInfo.InvariantCulture),
                _ => throw new JsonException("Expected a string or number value.")
            };
        }

        public override void Write(Utf8JsonWriter writer, string? value, JsonSerializerOptions options)
        {
            if (value == null)
                writer.WriteNullValue();
            else
                writer.WriteStringValue(value);
        }
    }

    public class TicketConfirmationRequest
    {
        public string? EndUserIp { get; set; }
        public string? TokenId { get; set; }
        public string? TraceId { get; set; }
        public string? PNR { get; set; }
        // Accept both JSON forms: "BookingId": "2170810" and
        // "BookingId": 2170810.
        [JsonConverter(typeof(FlexibleStringJsonConverter))]
        public string? BookingId { get; set; }

        // ✅ MISSING — TBO Doc: IsPriceChanged flow
        public bool IsPriceChangeAccepted { get; set; }
        public bool IsPriceChangedAccepted { get; set; }
        public bool IsTimeChangedAccepted { get; set; }

        // Optional validation context for clients that want the final Ticket
        // call checked against the latest FareQuote as well.
        public string? ResultIndex { get; set; }
        public List<Passenger>? Passengers { get; set; }
        public string? AirlineCode { get; set; }
        public string? Source { get; set; }
        public string? DestinationAirportCode { get; set; }
        public bool IsLCC { get; set; }
        public bool IsInternational { get; set; }
        public GstDetails? GST { get; set; }

        // ✅ MISSING — TBO Doc: Passport array for international ConfirmTicket
        public List<PassportInfo>? Passport { get; set; }
    }

    public class PassportInfo
    {
        public int PaxId { get; set; }
        public string? PassportNo { get; set; }
        public DateTime? PassportExpiry { get; set; }
        public DateTime? PassportIssueDate { get; set; }
        public string? PassportIssueCountryCode { get; set; }
        public DateTime? DateOfBirth { get; set; }
    }
}
