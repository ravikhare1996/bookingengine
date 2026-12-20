using System.ComponentModel.DataAnnotations;
using static CommonTbo.generaltbo;

namespace WebApi.Models.HotelAPi;

[System.Text.Json.Serialization.JsonUnmappedMemberHandling(System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow)]
public class HotelBookRequest : IValidatableObject
{
    public string EndUserIp { get; set; } = string.Empty;
    [Required, StringLength(4096)] public string BookingCode { get; set; } = string.Empty;
    [Required, StringLength(2, MinimumLength = 2)] public string GuestNationality { get; set; } = string.Empty;
    [Newtonsoft.Json.JsonConverter(typeof(FlexibleBooleanJsonConverter))]
    public bool IsVoucherBooking { get; set; }
    public decimal NetAmount { get; set; }
    [MinLength(1)] public List<HotelRoomDetail> HotelRoomsDetails { get; set; } = new();
    public int? RequestedBookingMode { get; set; }
    [StringLength(25, MinimumLength = 5)] public string? ClientReferenceId { get; set; }
    public string? TokenId { get; set; }
    public string? TraceId { get; set; }
    public int? AgencyId { get; set; }
    // Compatibility for older single-room clients; never sent at the supplier root.
    public List<HotelPassenger> HotelPassenger { get; set; } = new();
    public bool ShouldSerializeHotelPassenger() => false;
    public IEnumerable<HotelPassenger> GetPassengers() => HotelRoomsDetails.SelectMany(r => r.HotelPassenger);

    public void NormalizeRooms()
    {
        if (HotelPassenger == null || HotelRoomsDetails == null || HotelRoomsDetails.Any(r => r == null || r.HotelPassenger == null))
            throw new ValidationException("Room and passenger lists must not be null.");
        if (HotelPassenger.Count == 0) return;
        if (HotelRoomsDetails.Count != 1 || HotelRoomsDetails[0].HotelPassenger.Count != 0)
            throw new ValidationException("Supply passengers inside each room for multi-room bookings; do not mix passenger formats.");
        HotelRoomsDetails[0].HotelPassenger = HotelPassenger;
        HotelPassenger = new();
    }
    public bool? IsPackageFare { get; set; }
    public bool IsCorporate { get; set; }
    public bool? IsPackageDetailsMandatory { get; set; }
    public ArrivalTransport? ArrivalTransport { get; set; }
    public DepartureTransport? DepartureTransport { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (HotelPassenger == null || HotelRoomsDetails == null || HotelRoomsDetails.Any(r => r == null || r.HotelPassenger == null || r.HotelPassenger.Any(p => p == null)) || HotelPassenger.Any(p => p == null))
        { yield return new ValidationResult("Room and passenger lists must not contain null values."); yield break; }
        if (NetAmount <= 0) yield return new ValidationResult("NetAmount must be greater than zero.");
        if (ClientReferenceId != null && (string.IsNullOrWhiteSpace(ClientReferenceId) || ClientReferenceId.Length is < 5 or > 25))
            yield return new ValidationResult("ClientReferenceId, when provided, must contain 5 to 25 characters.");
        if (!System.Net.IPAddress.TryParse(EndUserIp, out var ip) || ip.AddressFamily != System.Net.Sockets.AddressFamily.InterNetwork)
            yield return new ValidationResult("EndUserIp must be a valid IPv4 address.");
        if (string.IsNullOrWhiteSpace(GuestNationality) || GuestNationality.Length != 2 || !GuestNationality.All(char.IsAsciiLetter))
            yield return new ValidationResult("GuestNationality must be a two-letter country code.");
        if (HotelPassenger.Count > 0)
        {
            if (HotelRoomsDetails.Count != 1 || HotelRoomsDetails[0].HotelPassenger.Count != 0)
            { yield return new ValidationResult("Supply passengers inside each room; do not mix passenger formats."); yield break; }
        }
        if (HotelRoomsDetails.Count is < 1 or > 6)
            yield return new ValidationResult("Booking allows 1 to 6 rooms per request.");
        if (HotelRoomsDetails.Any(r => !string.IsNullOrWhiteSpace(r.BookingCode) && r.BookingCode != BookingCode))
            yield return new ValidationResult("All rooms must belong to the top-level BookingCode offer.");
        var groups = HotelPassenger.Count > 0 ? new[] { HotelPassenger } : HotelRoomsDetails.Select(r => r.HotelPassenger);
        foreach (var passengers in groups)
        {
            if (passengers.Count == 0) yield return new ValidationResult("Every room requires passengers.");
            if (passengers.Count(p => p.LeadPassenger) != 1) yield return new ValidationResult("Exactly one lead passenger is required per room.");
            if (passengers.Any(p => p.LeadPassenger && (p.PaxType != PaxType.Adult || string.IsNullOrWhiteSpace(p.Email) || string.IsNullOrWhiteSpace(p.Phoneno))))
                yield return new ValidationResult("Each room requires an adult lead passenger with email and phone.");
            if (passengers.Any(p => string.IsNullOrWhiteSpace(p.Title) || string.IsNullOrWhiteSpace(p.FirstName) || string.IsNullOrWhiteSpace(p.LastName))) yield return new ValidationResult("Every passenger requires title, first name, and last name.");
            if (passengers.Any(p => global::WebApi.Models.HotelAPi.HotelPassenger.CanonicalTitle(p.Title, p.PaxType == PaxType.Child) == null))
                yield return new ValidationResult("Passenger title must be Mr, Mrs, or Ms.");
            if (passengers.Any(p => p.FirstName?.Length is < 2 or > 25 || p.LastName?.Length is < 2 or > 25))
                yield return new ValidationResult("Passenger first and last names must contain 2 to 25 characters.");
            if (passengers.Any(p => new[] { p.FirstName, p.LastName }.Any(n => n != null && n.Any(c => !char.IsLetter(c) && c != ' '))))
                yield return new ValidationResult("Special characters are not allowed in passenger first or last names.");
            if (passengers.Any(p => p.PaxType is not (PaxType.Adult or PaxType.Child))) yield return new ValidationResult("PaxType must be 1 or 2.");
            if (passengers.Any(p => p.PaxType == PaxType.Child && (!p.Age.HasValue || p.Age is < 0 or > 17))) yield return new ValidationResult("Every child passenger requires an age from 0 to 17, matching the Search occupancy.");
        }
    }
}

[System.Text.Json.Serialization.JsonUnmappedMemberHandling(System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow)]
public class HotelRoomDetail
{
    public string? BookingCode { get; set; }
    public bool ShouldSerializeBookingCode() => false;
    public List<HotelPassenger> HotelPassenger { get; set; } = new();
}

[System.Text.Json.Serialization.JsonUnmappedMemberHandling(System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow)]
public class HotelPassenger
{
    // The official JSON sample uses Mr.; the method table uses Mr.
    // Accept either spelling, but send only the documented canonical values.
    public static string? CanonicalTitle(string? title, bool isChild = false) => title?.Trim().TrimEnd('.').ToUpperInvariant() switch
    {
        "MR" => "Mr", "MRS" => "Mrs", "MISS" => "Ms", "MS" => "Ms",
        "MASTER" or "MSTR" when isChild => "Mr", _ => null
    };
    public string Title { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string MiddleName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Phoneno { get; set; }
    public string? Email { get; set; }
    public PaxType PaxType { get; set; }
    public bool LeadPassenger { get; set; }
    public int? Age { get; set; }
    public string? PassportNo { get; set; }
    public DateTime? PassportIssueDate { get; set; }
    public DateTime? PassportExpDate { get; set; }
    public string? PAN { get; set; }
    public int PaxId { get; set; }
    public string? GSTCompanyAddress { get; set; }
    public string? GSTCompanyContactNumber { get; set; }
    public string? GSTCompanyName { get; set; }
    public string? GSTNumber { get; set; }
    public string? GSTCompanyEmail { get; set; }
}

public class ArrivalTransport
{
    public int ArrivalTransportType { get; set; }
    public string TransportInfoId { get; set; } = string.Empty;
    public DateTime Time { get; set; }
}

public enum PaxType { Adult = 1, Child = 2 }

public class DepartureTransport
{
    public int DepartureTransportType { get; set; }
    public string TransportInfoId { get; set; } = string.Empty;
    public DateTime Time { get; set; }
}

public class FlexibleBooleanJsonConverter : Newtonsoft.Json.JsonConverter<bool>
{
    public override bool ReadJson(Newtonsoft.Json.JsonReader reader, Type objectType, bool existingValue, bool hasExistingValue, Newtonsoft.Json.JsonSerializer serializer)
    {
        if (reader.TokenType == Newtonsoft.Json.JsonToken.Boolean) return (bool)reader.Value!;
        if (reader.TokenType == Newtonsoft.Json.JsonToken.Integer) return Convert.ToInt64(reader.Value) != 0;
        if (reader.TokenType == Newtonsoft.Json.JsonToken.String)
        {
            var str = reader.Value?.ToString();
            if (bool.TryParse(str, out var b)) return b;
            if (int.TryParse(str, out var n)) return n != 0;
            return false;
        }
        if (reader.TokenType == Newtonsoft.Json.JsonToken.StartObject)
        {
            var token = Newtonsoft.Json.Linq.JToken.Load(reader);
            if (token is Newtonsoft.Json.Linq.JObject obj)
            {
                var val = obj["isVoucherBooking"] ?? obj["IsVoucherBooking"] ?? obj["isVoucher"] ?? obj["IsVoucher"] ?? obj["voucher"] ?? obj["value"];
                if (val != null)
                {
                    if (val.Type == Newtonsoft.Json.Linq.JTokenType.Boolean) return (bool)val;
                    if (bool.TryParse(val.ToString(), out var b)) return b;
                }
            }
            return false;
        }
        return false;
    }

    public override void WriteJson(Newtonsoft.Json.JsonWriter writer, bool value, Newtonsoft.Json.JsonSerializer serializer)
    {
        writer.WriteValue(value);
    }
}
