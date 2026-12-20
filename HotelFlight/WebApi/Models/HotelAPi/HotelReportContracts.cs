using System.ComponentModel.DataAnnotations;

namespace WebApi.Models.HotelAPi;

public sealed class HotelSyncQuery
{
    [Range(1, int.MaxValue)] public int? CityId { get; set; }
    public string? Status { get; set; }
    [StringLength(150)] public string? Search { get; set; }
    [StringLength(150)] public string? HotelName { get; set; }
    [Range(1, long.MaxValue)] public long? HotelCode { get; set; }
    [Range(1, 1000000)] public int Page { get; set; } = 1;
    [Range(1, 100)] public int PageSize { get; set; } = 50;
    public string Sort { get; set; } = "hotelCode";
}
public sealed class HotelSyncJobRequest
{
    public string Mode { get; set; } = "pendingDetails";
    public List<int> CityIds { get; set; } = new();
    public List<long> HotelCodes { get; set; } = new();
    [Range(1,100)] public int BatchSize { get; set; } = 25;
    [Range(1,100000)] public int MaxItems { get; set; } = 1000;
    [Required, StringLength(150, MinimumLength=8)] public string IdempotencyKey { get; set; } = "";
}
public sealed class HotelBookingReportRequest
{
    public DateOnly? FromDate { get; set; }
    public DateOnly? ToDate { get; set; }
    [StringLength(40)] public string? BookingStatus { get; set; }
    [Range(1,int.MaxValue)] public int? CityId { get; set; }
    [StringLength(150)] public string? Search { get; set; }
    [Range(1,1000000)] public int Page { get; set; } = 1;
    [Range(1,100)] public int PageSize { get; set; } = 50;
    public (DateTime? From, DateTime? Until) UtcRange()
    {
        if (FromDate > ToDate || ToDate == DateOnly.MaxValue) throw new ArgumentException("Invalid date range.");
        return (FromDate?.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc),
            ToDate?.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc));
    }
}
public sealed class HotelSyncOutcome
{
    public Guid RequestId { get; set; } = Guid.NewGuid();
    public int Requested { get; set; } = 1;
    public int Processed { get; set; }
    public int Succeeded { get; set; }
    public int Failed { get; set; }
    public int Skipped { get; set; }
    public int? DetailsPending { get; set; }
    public int ImagesRecovered { get; set; }
    public string? FailureCode { get; set; }
    public string? FailureMessage { get; set; }
    public string? FailureDiagnostic { get; set; }
    public int? RetryAfterSeconds { get; set; }
}
