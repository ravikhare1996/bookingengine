using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace WebApi.PriceHint
{
    public class HotelPriceHintRepository
    {
        private readonly string _connectionString;

        public HotelPriceHintRepository(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("ConnStr")!;
        }

        public async Task<int> GetExpiredCountAsync()
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(@"
            SELECT COUNT(*)
            FROM HMS.HotelPriceHints
            WHERE ExpiresAt < SYSUTCDATETIME()
               OR HotelCode NOT IN (SELECT HotelCode FROM HMS.HotelPriceHints)", conn);

            await conn.OpenAsync();
            return (int)await cmd.ExecuteScalarAsync();
        }

        public async Task<List<(long HotelCode, string CountryCode)>> GetHotelsNeedingUpdateAsync(int batchSize)
        {
            var result = new List<(long, string)>();

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(@"
            SELECT TOP (@BatchSize) H.HotelCode, H.CountryCode
            FROM HMS.Hotels H
            LEFT JOIN HMS.HotelPriceHints P ON H.HotelCode = P.HotelCode
            WHERE (P.HotelCode IS NULL OR P.ExpiresAt < SYSUTCDATETIME()) and H.Detail_Updated=1
            ORDER BY ISNULL(P.LastUpdated, '2000-01-01')", conn);

            cmd.Parameters.AddWithValue("@BatchSize", batchSize);

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                result.Add((reader.GetInt64(0), reader.GetString(1)));
            }

            return result;
        }

        public async Task UpsertPriceHintAsync(
            long hotelCode,
            string currency,
            decimal minPrice,
            decimal normalizedPrice,
            DateTime checkIn,
            DateTime checkOut,
            DateTime expiresAt)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(@"
            MERGE HMS.HotelPriceHints AS T
            USING (SELECT @HotelCode AS HotelCode) AS S
            ON T.HotelCode = S.HotelCode
            WHEN MATCHED THEN UPDATE SET
                Currency=@Currency,
                MinPrice=@MinPrice,
                NormalizedPriceINR=@NormalizedPrice,
                SampleCheckIn=@CheckIn,
                SampleCheckOut=@CheckOut,
                LastUpdated=SYSUTCDATETIME(),
                ExpiresAt=@ExpiresAt
            WHEN NOT MATCHED THEN INSERT
                (HotelCode,Currency,MinPrice,NormalizedPriceINR,
                 SampleCheckIn,SampleCheckOut,LastUpdated,ExpiresAt)
            VALUES
                (@HotelCode,@Currency,@MinPrice,@NormalizedPrice,
                 @CheckIn,@CheckOut,SYSUTCDATETIME(),@ExpiresAt);", conn);

            cmd.Parameters.AddWithValue("@HotelCode", hotelCode);
            cmd.Parameters.AddWithValue("@Currency", currency);
            cmd.Parameters.AddWithValue("@MinPrice", minPrice);
            cmd.Parameters.AddWithValue("@NormalizedPrice", normalizedPrice);
            cmd.Parameters.AddWithValue("@CheckIn", checkIn);
            cmd.Parameters.AddWithValue("@CheckOut", checkOut);
            cmd.Parameters.AddWithValue("@ExpiresAt", expiresAt);

            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task MarkSoldOutAsync(long hotelCode)
        {
            const string sql = @"
MERGE HMS.HotelPriceHints AS target
USING (SELECT @HotelCode AS HotelCode) AS src
ON target.HotelCode = src.HotelCode
WHEN MATCHED THEN
    UPDATE SET
        Currency = NULL,
        MinPrice = NULL,
        NormalizedPriceINR = NULL,
        IsSoldOut = 1,
        ExpiresAt = DATEADD(HOUR, 12, SYSUTCDATETIME()),
        LastUpdated = SYSUTCDATETIME(),
        FailureReason = NULL
WHEN NOT MATCHED THEN
    INSERT (
        HotelCode,
        Currency,
        MinPrice,
        NormalizedPriceINR,
        IsSoldOut,
        ExpiresAt,
        LastUpdated
    )
    VALUES (
        @HotelCode,
        NULL,
        NULL,
        NULL,
        1,
        DATEADD(HOUR, 12, SYSUTCDATETIME()),
        SYSUTCDATETIME()
    );";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@HotelCode", hotelCode);

            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task MarkFailedAsync(long hotelCode, string reason)
        {
            const string sql = @"
MERGE HMS.HotelPriceHints AS target
USING (SELECT @HotelCode AS HotelCode) AS src
ON target.HotelCode = src.HotelCode
WHEN MATCHED THEN
    UPDATE SET
        Currency = NULL,
        RawPrice = NULL,
        NormalizedPrice = NULL,
        IsSoldOut = 0,
        FailureReason = LEFT(@Reason, 255),
        ExpiresAt = DATEADD(MINUTE, 30, SYSUTCDATETIME()),
        LastUpdated = SYSUTCDATETIME()
WHEN NOT MATCHED THEN
    INSERT (
        HotelCode,
        Currency,
        RawPrice,
        NormalizedPrice,
        IsSoldOut,
        FailureReason,
        ExpiresAt,
        LastUpdated
    )
    VALUES (
        @HotelCode,
        NULL,
        NULL,
        NULL,
        0,
        LEFT(@Reason, 255),
        DATEADD(MINUTE, 30, SYSUTCDATETIME()),
        SYSUTCDATETIME()
    );";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@HotelCode", hotelCode);
            cmd.Parameters.AddWithValue("@Reason", reason ?? "Unknown failure");

            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }

    }

}
