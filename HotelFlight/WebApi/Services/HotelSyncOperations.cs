using WebApi.Models.HotelAPi;
namespace WebApi.Services;
public sealed class HotelSyncOperations(
    HotelReportDb db,
    HotelDetailSyncService details,
    HotelSyncService master,
    ILogger<HotelSyncOperations> logger)
{
    public async Task<HotelSyncOutcome> Master(int cityId,CancellationToken ct)
    {
        if(cityId<=0)throw new ArgumentException("City_Id must be positive.");
        var result=new HotelSyncOutcome();
        await using var c=db.Connect(true);await c.OpenAsync(ct);
        using var gate=HotelReportDb.Command(c,"DECLARE @r int;EXEC @r=sp_getapplock @Resource=@key,@LockMode='Exclusive',@LockOwner='Session',@LockTimeout=0;SELECT @r",("@key","hotel-master:"+cityId));
        if(Convert.ToInt32(await gate.ExecuteScalarAsync(ct))<0){result.Skipped=1;result.FailureCode="SYNC_IN_PROGRESS";result.RetryAfterSeconds=10;return result;}
        result.Processed=1;
        try {await master.SyncHotelsForCityAsync(cityId);result.Succeeded=1;}
        catch(Exception ex)
        {
            result.Failed=1;
            result.FailureCode=HotelReportDb.SafeFailure(ex);
            result.FailureMessage=HotelReportDb.FailureMessage(result.FailureCode);
            result.FailureDiagnostic=HotelReportDb.FailureDiagnostic(ex);
            result.RetryAfterSeconds=60;
            logger.LogError(ex,
                "Hotel master sync failed for city {CityId}, request {RequestId}; failure {FailureCode}.",
                cityId, result.RequestId, result.FailureCode);
        }
        return result;
    }

    public async Task<object> Batch(int cityId,int take,string mode,CancellationToken ct)
    {
        if(cityId<=0||take is <1 or >100||mode=="hotelMaster"||!HotelSyncJobs.Modes.Contains(mode))throw new ArgumentException("Provide cityId>0, take 1..100 and a detail-sync mode.");
        var rows=await db.Query(HotelSyncReports.Rows+$" SELECT TOP(@take) HotelCode FROM H WHERE CityId=@city AND {HotelSyncReports.Predicate(mode)} AND RetryEligible=1 ORDER BY HotelCode",ct,("@take",take),("@city",cityId));
        var result=new HotelSyncOutcome{Requested=take};var failures=new List<object>();
        foreach(var row in rows)
        {
            ct.ThrowIfCancellationRequested();var code=Convert.ToInt64(row["HotelCode"]);
            var one=await details.RunTrackedAsync(code,mode,ct);result.Processed+=one.Processed;result.Succeeded+=one.Succeeded;result.Failed+=one.Failed;result.Skipped+=one.Skipped;result.ImagesRecovered+=one.ImagesRecovered;
            if(one.FailureCode!=null){result.FailureCode=one.FailureCode;result.RetryAfterSeconds=one.RetryAfterSeconds;failures.Add(new {hotelCode=code,error=HotelReportDb.FailureMessage(one.FailureCode),failureCode=one.FailureCode});}
        }
        var pending=await db.Query("SELECT COUNT(*) n FROM HMS.Hotels WHERE City_ID=@city AND ISNULL(Detail_Updated,0)=0",ct,("@city",cityId));
        result.DetailsPending=Convert.ToInt32(pending[0]["n"]);
        return new {cityId,selected=rows.Count,result.Requested,result.Processed,result.Succeeded,result.Failed,result.Skipped,result.DetailsPending,result.ImagesRecovered,result.RequestId,result.FailureCode,result.RetryAfterSeconds,failures};
    }
}
