using WebApi.Models.HotelSearch;
namespace WebApi.Models.HotelAPi;

public class PreBookResponse
{
    public bool CorporateBookingsEnabled { get; set; }
    public string? SessionId { get; set; }
    public string? TraceId { get; set; }
    public string? BookingCode => HotelResult.Count == 1 && HotelResult[0].Rooms.Count == 1 ? HotelResult[0].Rooms[0].BookingCode : null;
    public string? Currency => HotelResult.Count == 1 ? HotelResult[0].Currency : null;
    public decimal? SellingPrice => HotelResult.Count == 1 && HotelResult[0].Rooms.Count == 1 ? HotelResult[0].Rooms[0].SellingPrice : null;
    public HotelPriceBreakdown? PriceBreakdown => HotelResult.Count == 1 && HotelResult[0].Rooms.Count == 1 ? HotelResult[0].Rooms[0].PriceBreakdown : null;
    public List<TboCancelPolicy>? CancelPolicies => HotelResult.Count == 1 && HotelResult[0].Rooms.Count == 1 ? HotelResult[0].Rooms[0].CancelPolicies : null;
    public Status? Status { get; set; }
    public List<PreBookHotel> HotelResult { get; set; } = new();
    public PreBookValidationInfo? ValidationInfo { get; set; }
    public DateTime VerifiedAtUtc { get; set; }
    // Null means no comparable prior price was supplied.
    public bool? PriceChanged { get; set; }
    public bool? CancellationPolicyChanged { get; set; }
    public DateTimeOffset? ExpiresAt { get; set; }
    public string? LastVoucherDate { get; set; }
    public string? LastCancellationDate { get; set; }
    // Accept both the documented LastCancellationDate name and the LCD alias
    // present in some supplier payloads. Never derive this deadline locally.
    public string? LastCancellationDeadline { get; set; }
    public string? HotelNorms { get; set; }
    public decimal? NoShowCharge { get; set; }
}

public class PreBookHotel
{
    public string HotelCode { get; set; } = "";
    public string Currency { get; set; } = "";
    public List<PreBookRoom> Rooms { get; set; } = new();
    public List<string> RateConditions { get; set; } = new();
}

public class PreBookRoom : TboRoom
{
    public string? LastVoucherDate { get; set; }
    public string? LastCancellationDate { get; set; }
    public HotelPriceBreakdown PriceBreakdown => new(null, NetTax, ServiceFee, null, NetAmount, Currency, TaxIncluded);
    public decimal? NetAmount { get; set; }
    public decimal? NetTax { get; set; }
    public decimal? RoomRate { get; set; }
    public decimal? RoomTax { get; set; }
    public decimal? RoomExtraGuestCharges { get; set; }
    public decimal? RoomChildCharges { get; set; }
    public decimal? ServiceFee { get; set; }
    public decimal? AgentCommission { get; set; }
    public string? LastCancellationDeadline { get; set; }
    public List<string> Amenities { get; set; } = new();
    public List<List<PreBookDayRate>> DayRates { get; set; } = new();
    public List<PreBookTax> TaxBreakup { get; set; } = new();
}
public class PreBookDayRate { public decimal BasePrice { get; set; } }
public class PreBookTax
{
    public TaxType TaxType { get; set; }
    public decimal TaxableAmount { get; set; }
    public decimal TaxPercentage { get; set; }
    public decimal TaxAmount { get; set; }
}
public class PreBookValidationInfo
{
    [Newtonsoft.Json.JsonIgnore]
    [System.Text.Json.Serialization.JsonExtensionData]
    public Dictionary<string, System.Text.Json.JsonElement> AdditionalFlags { get; set; } = new();
    public bool? PanMandatory { get; set; }
    public bool? PassportMandatory { get; set; }
    public bool? CorporateBookingAllowed { get; set; }
    // Supplier documentation also uses this spelling.
    [Newtonsoft.Json.JsonProperty("CorporateBokingAllowed")]
    private bool? CorporateBokingAllowed { set { if (!CorporateBookingAllowed.HasValue) CorporateBookingAllowed = value; } }
    public int? PanCountRequired { get; set; }
    public bool? SamePaxNameAllowed { get; set; }
    public bool? SpaceAllowed { get; set; }
    public bool? SpecialCharAllowed { get; set; }
    public bool? CharLimit { get; set; }
    public int? PaxNameMinLength { get; set; }
    public int? PaxNameMaxLength { get; set; }
    public bool? PackageFare { get; set; }
    public bool? PackageDetailsMandatory { get; set; }
    public bool? DepartureDetailsMandatory { get; set; }
    public bool? GSTAllowed { get; set; }
}
public enum TaxType { NotSet = 0, Tax_CGST = 1, Tax_IGST = 2, Tax_SGST = 3, Tax_TCS = 4, Tax_TDS = 5 }
public record HotelPriceBreakdown(decimal? BaseFare, decimal? Taxes, decimal? Fees, decimal? Discount, decimal? TotalPayable, string? Currency, bool? TaxIncluded);
