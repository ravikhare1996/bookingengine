using Microsoft.Data.SqlClient;
using WebApi.Models.HotelAPi;
namespace WebApi.Services;

public partial class HotelDetailSyncService
{
    public async Task SyncHotelAsync(long hotelCode)
    {
        var result = await RunTrackedAsync(hotelCode,"pendingDetails",CancellationToken.None);
        if(result.Failed>0) throw new InvalidOperationException(result.FailureCode);
    }
    public async Task<HotelSyncOutcome> RunTrackedAsync(long hotelCode,string mode,CancellationToken ct)
    {
        if(hotelCode<=0) throw new ArgumentException("HotelCode must be positive.");
        var result = new HotelSyncOutcome();
        var imageOnly = mode=="missingImages";
        await using var gate = new SqlConnection(new SqlConnectionStringBuilder(_connectionString) { Pooling=false }.ConnectionString); await gate.OpenAsync(ct);
        // Session lock is held until this connection closes, including supplier request and commit.
        using var acquire = HotelReportDb.Command(gate,"DECLARE @r int; EXEC @r=sp_getapplock @Resource=@key,@LockMode='Exclusive',@LockOwner='Session',@LockTimeout=0; SELECT @r",("@key","hotel-sync:"+hotelCode));
        if(Convert.ToInt32(await acquire.ExecuteScalarAsync(ct))<0) { result.Skipped=1; result.FailureCode="SYNC_IN_PROGRESS";result.RetryAfterSeconds=10;return result; }
        using var select = HotelReportDb.Command(gate,"""
SELECT ISNULL(h.Detail_Updated,0),s.DetailStatus,s.ImageStatus,s.LastSuccessUtc,s.NextRetryUtc,ISNULL(s.ConsecutiveFailures,0),
(SELECT COUNT(*) FROM HMS.HotelImages i WHERE i.HotelCode=h.HotelCode AND NULLIF(LTRIM(RTRIM(i.ImageUrl)),'') IS NOT NULL)
FROM HMS.Hotels h LEFT JOIN HMS.HotelSyncState s ON s.HotelCode=h.HotelCode WHERE h.HotelCode=@h
""",("@h",hotelCode));
        bool complete; string? status,images; DateTime? success,retry;int failures,before;
        using(var r = await select.ExecuteReaderAsync(ct))
        {
            if(!await r.ReadAsync(ct)) {result.Skipped=1;result.FailureCode="HOTEL_NOT_FOUND";return result;}
            complete=r.GetBoolean(0);status=r.IsDBNull(1)?null:r.GetString(1);images=r.IsDBNull(2)?null:r.GetString(2);
            success=r.IsDBNull(3)?null:r.GetDateTime(3);retry=r.IsDBNull(4)?null:r.GetDateTime(4);failures=r.GetInt32(5);before=r.GetInt32(6);
        }
        if(retry>DateTime.UtcNow || failures>=3)
        { result.Skipped=1;result.FailureCode=failures>=3?"RETRY_LIMIT":"RETRY_LATER";result.RetryAfterSeconds=retry>DateTime.UtcNow?(int)Math.Ceiling((retry.Value-DateTime.UtcNow).TotalSeconds):null;return result; }
        if((mode=="pendingDetails" && complete) || (mode=="failedDetails" && status!="failed") ||
           (mode=="staleDetails" && (!success.HasValue || success>=DateTime.UtcNow.AddDays(-15))) ||
           (imageOnly && (before>0 || images=="noImages" && success>=DateTime.UtcNow.AddDays(-15))))
        { result.Skipped=1;result.DetailsPending=complete?0:1;return result; }
        using(var start=HotelReportDb.Command(gate,"""
IF NOT EXISTS(SELECT 1 FROM HMS.HotelSyncState WHERE HotelCode=@h)
 INSERT HMS.HotelSyncState(HotelCode,ImageStatus) VALUES(@h,'notRequested');
UPDATE HMS.HotelSyncState SET LastAttemptUtc=SYSUTCDATETIME(),AttemptCount=AttemptCount+1 WHERE HotelCode=@h;
""",("@h",hotelCode))) await start.ExecuteNonQueryAsync(ct);
        result.Processed=1;
        try
        {
            // Work continues to a persisted outcome if the HTTP caller disconnects.
            await SyncHotelCoreAsync(hotelCode,imageOnly);
            using var count = HotelReportDb.Command(gate,"SELECT COUNT(*) FROM HMS.HotelImages WHERE HotelCode=@h AND NULLIF(LTRIM(RTRIM(ImageUrl)),'') IS NOT NULL",("@h",hotelCode));
            var after=Convert.ToInt32(await count.ExecuteScalarAsync());
            result.ImagesRecovered=before==0?after:0;result.Succeeded=1;result.DetailsPending=imageOnly&&!complete?1:0;
        }
        catch(Exception ex)
        {
            var code=HotelReportDb.SafeFailure(ex);var seconds=60*(1<<Math.Min(failures,2));
            using var fail=HotelReportDb.Command(gate,"""
UPDATE HMS.HotelSyncState SET DetailStatus=CASE WHEN @images=1 THEN DetailStatus ELSE 'failed' END,
ImageStatus='failed',
ConsecutiveFailures=ConsecutiveFailures+1,LastErrorCode=@error,LastErrorMessage=@message,
NextRetryUtc=DATEADD(second,@seconds,SYSUTCDATETIME()) WHERE HotelCode=@h
""",("@h",hotelCode),("@images",imageOnly),("@error",code),("@message",HotelReportDb.FailureMessage(code)),("@seconds",seconds));
            await fail.ExecuteNonQueryAsync();result.Failed=1;result.FailureCode=code;result.RetryAfterSeconds=seconds;result.DetailsPending=complete?0:1;
        }
        return result;
    }
}

