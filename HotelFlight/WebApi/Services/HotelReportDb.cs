using Microsoft.Data.SqlClient;
using System.Data;

namespace WebApi.Services;

public sealed class HotelReportDb(IConfiguration configuration)
{
    public SqlConnection Connect(bool sessionLock = false) => new(new SqlConnectionStringBuilder(configuration.GetConnectionString("ConnStr")) { Pooling = !sessionLock }.ConnectionString);
    public static SqlCommand Command(SqlConnection c, string sql, params (string Name, object? Value)[] args)
    {
        var cmd = new SqlCommand(sql, c) { CommandTimeout = 60 };
        foreach (var (name, value) in args) cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        return cmd;
    }
    public async Task<List<Dictionary<string, object?>>> Query(string sql, CancellationToken ct = default, params (string Name, object? Value)[] args)
    {
        await using var c = Connect(); await c.OpenAsync(ct);
        await using var cmd = Command(c, sql, args);
        await using var r = await cmd.ExecuteReaderAsync(ct);
        var rows = new List<Dictionary<string, object?>>();
        while (await r.ReadAsync(ct))
        {
            var row = new Dictionary<string, object?>();
            for (int i = 0; i < r.FieldCount; i++)
                row[r.GetName(i)] = r.IsDBNull(i) ? null : r.GetValue(i) is DateTime d
                    ? DateTime.SpecifyKind(d, DateTimeKind.Utc) : r.GetValue(i);
            rows.Add(row);
        }
        return rows;
    }
    public async Task<int> Execute(string sql, CancellationToken ct = default, params (string Name, object? Value)[] args)
    {
        await using var c = Connect(); await c.OpenAsync(ct);
        await using var cmd = Command(c, sql, args); return await cmd.ExecuteNonQueryAsync(ct);
    }
    public static string SafeFailure(Exception ex) => ex switch
    {
        OperationCanceledException => "SYNC_TIMEOUT",
        HotelStaticApiException staticApiException => staticApiException.FailureCode,
        HttpRequestException { StatusCode: { } statusCode } => $"SUPPLIER_HTTP_{(int)statusCode}",
        HttpRequestException => "SUPPLIER_HTTP_ERROR",
        Newtonsoft.Json.JsonException => "SUPPLIER_INVALID_RESPONSE",
        InvalidOperationException => "SYNC_INVALID_DATA",
        SqlException => "SYNC_DATABASE_ERROR",
        FormatException or InvalidCastException => "SYNC_INVALID_DATA",
        _ => "SYNC_UNEXPECTED_ERROR"
    };

    public static string FailureMessage(string code)
    {
        if (code.StartsWith("SUPPLIER_HTTP_", StringComparison.Ordinal) &&
            int.TryParse(code["SUPPLIER_HTTP_".Length..], out var httpStatus))
            return $"Static hotel API returned HTTP {httpStatus}. Check its configured endpoint, credentials and access.";

        if (code.StartsWith("SUPPLIER_STATUS_", StringComparison.Ordinal) &&
            int.TryParse(code["SUPPLIER_STATUS_".Length..], out var supplierStatus))
            return $"Static hotel API rejected the request with status {supplierStatus}. Check credentials and city-code access.";

        return code switch
        {
            "SYNC_TIMEOUT" => "Hotel master sync timed out. Retry later.",
            "SUPPLIER_HTTP_ERROR" => "Could not connect to the static hotel API. Check network access and its configured endpoint.",
            "SUPPLIER_EMPTY_HOTEL_LIST" => "Static hotel API returned no hotel records for this city. Check the city code and static API access.",
            "SUPPLIER_NO_VALID_HOTELS" => "Static hotel API returned no valid hotel records for this city. Check supplier hotel names and country data.",
            "SUPPLIER_INVALID_RESPONSE" or "SUPPLIER_INVALID_STATUS" => "Static hotel API returned an invalid response. Check its response and configured credentials.",
            "SYNC_DATABASE_ERROR" => "Database update failed while saving hotel master data. Check the API logs using the requestId.",
            "SYNC_INVALID_DATA" => "Static hotel API returned hotel data that could not be saved. Check the API logs using the requestId.",
            _ => "Hotel master sync failed unexpectedly. Check the API logs using the requestId."
        };
    }

    public static string FailureDiagnostic(Exception exception) => exception switch
    {
        SqlException sqlException => $"SQL error number {sqlException.Number}.",
        HttpRequestException { StatusCode: { } statusCode } => $"Supplier HTTP status {(int)statusCode}.",
        HotelStaticApiException staticApiException => $"Static supplier response code {staticApiException.FailureCode}.",
        Newtonsoft.Json.JsonException => "Static supplier response could not be parsed.",
        _ => $"Unexpected {exception.GetType().Name}."
    };
}
