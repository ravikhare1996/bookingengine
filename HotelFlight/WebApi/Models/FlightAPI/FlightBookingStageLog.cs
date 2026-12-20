namespace WebApi.Models.FlightAPI;

public sealed record FlightBookingStageLog
{
    public string CorrelationId { get; init; } = string.Empty;
    public string Stage { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public string? Operation { get; init; }
    public string? TraceId { get; init; }
    public string? TokenId { get; init; }
    public string? ResultIndex { get; init; }
    public string? Pnr { get; init; }
    public int? SupplierBookingId { get; init; }
    public int? ErrorCode { get; init; }
    public int? HttpStatus { get; init; }
    public bool? IsLcc { get; init; }
    public bool? IsRoundTrip { get; init; }
    public long DurationMs { get; init; }
    public string? Message { get; init; }
    public string? DetailsJson { get; init; }
    public string? RequestJson { get; init; }
    public string? FailureType { get; init; }
    public string? FailureReason { get; init; }
    public string? SupplierMessage { get; init; }
    public string? ValidationErrorsJson { get; init; }
    public string? ResponseSummaryJson { get; init; }
    public string? ExceptionType { get; init; }
    public string? ExceptionMessage { get; init; }
    public string? ExceptionStackTrace { get; init; }
    public DateTime CreatedUtc { get; init; } = DateTime.UtcNow;
}
