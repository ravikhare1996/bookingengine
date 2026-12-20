using System.Security.Cryptography;
using System.Text;
using System.Threading.Channels;
using Microsoft.Extensions.Logging;
using WebApi.Models.FlightAPI;

namespace WebApi.Services;

public sealed class FlightBookingAuditQueue
{
    private readonly Channel<FlightBookingStageLog> _channel =
        Channel.CreateBounded<FlightBookingStageLog>(new BoundedChannelOptions(2048)
        {
            SingleReader = true,
            SingleWriter = false,
            FullMode = BoundedChannelFullMode.Wait,
            AllowSynchronousContinuations = false
        });

    public ChannelReader<FlightBookingStageLog> Reader => _channel.Reader;

    public bool TryWrite(FlightBookingStageLog entry) => _channel.Writer.TryWrite(entry);
}

public sealed class FlightBookingAuditService
{
    private readonly FlightBookingAuditQueue _queue;
    private readonly ILogger<FlightBookingAuditService> _logger;

    public FlightBookingAuditService(
        FlightBookingAuditQueue queue,
        ILogger<FlightBookingAuditService> logger)
    {
        _queue = queue;
        _logger = logger;
    }

    public void Record(FlightBookingStageLog entry)
    {
        var safeEntry = entry with
        {
            TokenId = Fingerprint(entry.TokenId),
            TraceId = Truncate(entry.TraceId, 150),
            ResultIndex = Truncate(entry.ResultIndex, 2000),
            Pnr = Truncate(entry.Pnr, 50),
            Message = Truncate(entry.Message, 1000),
            DetailsJson = Truncate(entry.DetailsJson, 4000),
            RequestJson = FlightPrivacy.Redact(entry.RequestJson),
            FailureType = Truncate(entry.FailureType, 50),
            FailureReason = Truncate(entry.FailureReason, 2000),
            SupplierMessage = Truncate(entry.SupplierMessage, 2000),
            ValidationErrorsJson = Truncate(entry.ValidationErrorsJson, 8000),
            ResponseSummaryJson = Truncate(FlightPrivacy.Redact(entry.ResponseSummaryJson), 8000),
            ExceptionType = Truncate(entry.ExceptionType, 300),
            ExceptionMessage = Truncate(entry.ExceptionMessage, 2000),
            ExceptionStackTrace = Truncate(entry.ExceptionStackTrace, 8000),
            CreatedUtc = DateTime.UtcNow
        };

        _logger.LogInformation(
            "Flight stage {Stage} finished with {Status}. CorrelationId={CorrelationId}, TraceId={TraceId}, ErrorCode={ErrorCode}, DurationMs={DurationMs}",
            safeEntry.Stage,
            safeEntry.Status,
            safeEntry.CorrelationId,
            safeEntry.TraceId,
            safeEntry.ErrorCode,
            safeEntry.DurationMs);

        if (!_queue.TryWrite(safeEntry))
            _logger.LogWarning("Flight audit queue is full; stage log was dropped. CorrelationId={CorrelationId}, Stage={Stage}", safeEntry.CorrelationId, safeEntry.Stage);
    }

    private static string? Fingerprint(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(value));
        return Convert.ToHexString(bytes);
    }

    private static string? Truncate(string? value, int maxLength)
    {
        if (string.IsNullOrEmpty(value) || value.Length <= maxLength)
            return value;

        return value[..maxLength];
    }
}

public sealed class FlightBookingAuditWriter : BackgroundService
{
    private readonly FlightBookingAuditQueue _queue;
    private readonly IConfiguration _configuration;
    private readonly ILogger<FlightBookingAuditWriter> _logger;

    public FlightBookingAuditWriter(
        FlightBookingAuditQueue queue,
        IConfiguration configuration,
        ILogger<FlightBookingAuditWriter> logger)
    {
        _queue = queue;
        _configuration = configuration;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var entry in _queue.Reader.ReadAllAsync(stoppingToken))
        {
            await PersistAsync(entry, stoppingToken);
        }
    }

    private async Task PersistAsync(FlightBookingStageLog entry, CancellationToken cancellationToken)
    {
        var connectionString = _configuration.GetConnectionString("ConnStr");
        if (string.IsNullOrWhiteSpace(connectionString))
            return;

        try
        {
            await using var connection = new Microsoft.Data.SqlClient.SqlConnection(connectionString);
            await connection.OpenAsync(cancellationToken);
            await using var command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO FlightBookingStageLogs
                (CorrelationId, Stage, Status, Operation, TraceId, TokenFingerprint,
                 ResultIndex, PNR, SupplierBookingId, ErrorCode, HttpStatus, IsLcc,
                 IsRoundTrip, DurationMs, Message, DetailsJson, RequestJson, FailureType,
                 FailureReason, SupplierMessage, ValidationErrorsJson, ResponseSummaryJson,
                 ExceptionType, ExceptionMessage, ExceptionStackTrace, CreatedUtc)
                VALUES
                (@CorrelationId, @Stage, @Status, @Operation, @TraceId, @TokenFingerprint,
                 @ResultIndex, @PNR, @SupplierBookingId, @ErrorCode, @HttpStatus, @IsLcc,
                 @IsRoundTrip, @DurationMs, @Message, @DetailsJson, @RequestJson, @FailureType,
                 @FailureReason, @SupplierMessage, @ValidationErrorsJson, @ResponseSummaryJson,
                 @ExceptionType, @ExceptionMessage, @ExceptionStackTrace, @CreatedUtc)
                """;

            Add(command, "@CorrelationId", entry.CorrelationId);
            Add(command, "@Stage", entry.Stage);
            Add(command, "@Status", entry.Status);
            Add(command, "@Operation", entry.Operation);
            Add(command, "@TraceId", entry.TraceId);
            Add(command, "@TokenFingerprint", entry.TokenId);
            Add(command, "@ResultIndex", entry.ResultIndex);
            Add(command, "@PNR", entry.Pnr);
            Add(command, "@SupplierBookingId", entry.SupplierBookingId);
            Add(command, "@ErrorCode", entry.ErrorCode);
            Add(command, "@HttpStatus", entry.HttpStatus);
            Add(command, "@IsLcc", entry.IsLcc);
            Add(command, "@IsRoundTrip", entry.IsRoundTrip);
            Add(command, "@DurationMs", entry.DurationMs);
            Add(command, "@Message", entry.Message);
            Add(command, "@DetailsJson", entry.DetailsJson);
            Add(command, "@RequestJson", entry.RequestJson);
            Add(command, "@FailureType", entry.FailureType);
            Add(command, "@FailureReason", entry.FailureReason);
            Add(command, "@SupplierMessage", entry.SupplierMessage);
            Add(command, "@ValidationErrorsJson", entry.ValidationErrorsJson);
            Add(command, "@ResponseSummaryJson", entry.ResponseSummaryJson);
            Add(command, "@ExceptionType", entry.ExceptionType);
            Add(command, "@ExceptionMessage", entry.ExceptionMessage);
            Add(command, "@ExceptionStackTrace", entry.ExceptionStackTrace);
            Add(command, "@CreatedUtc", entry.CreatedUtc);

            await command.ExecuteNonQueryAsync(cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unable to persist flight stage log. CorrelationId={CorrelationId}, Stage={Stage}", entry.CorrelationId, entry.Stage);
        }
    }

    private static void Add(
        Microsoft.Data.SqlClient.SqlCommand command,
        string name,
        object? value)
    {
        command.Parameters.AddWithValue(name, value ?? DBNull.Value);
    }
}
