using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using WebApi.Models.HotelAPi;
namespace WebApi.Services;

public sealed class HotelSyncJobs(HotelReportDb db)
{
    public static readonly string[] Modes=["hotelMaster","pendingDetails","missingImages","failedDetails","staleDetails"];
    static string Hash(string text)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
    public async Task<Guid> Create(HotelSyncJobRequest request,string? actor,string? company,CancellationToken ct)
    {
        if(!Modes.Contains(request.Mode)||request.CityIds==null||request.HotelCodes==null||request.CityIds.Any(x=>x<=0)||request.HotelCodes.Any(x=>x<=0)||request.CityIds.Count>1000||request.HotelCodes.Count>10000||request.CityIds.Count+request.HotelCodes.Count==0)
            throw new ArgumentException("Supply valid mode and cityIds or hotelCodes (up to 1000 cities / 10000 hotels).");
        if(request.Mode=="hotelMaster" && (request.CityIds.Count==0||request.HotelCodes.Count>0)) throw new ArgumentException("hotelMaster requires cityIds only.");
        if(request.BatchSize is <1 or >100 || request.MaxItems is <1 or >100000 || string.IsNullOrWhiteSpace(request.IdempotencyKey)||request.IdempotencyKey.Length>150)throw new ArgumentException("Invalid batchSize, maxItems or idempotencyKey.");
        var cities=string.Join(',',request.CityIds.Distinct().Order());var hotels=string.Join(',',request.HotelCodes.Distinct().Order());
        var hash=Hash(JsonSerializer.Serialize(new {request.Mode,cities,hotels,request.BatchSize,request.MaxItems}));
        var key=Hash(request.IdempotencyKey);var id=Guid.NewGuid();
        await using var c=db.Connect();await c.OpenAsync(ct);await using var tx=await c.BeginTransactionAsync(ct);
        using(var cmd=HotelReportDb.Command(c,"SELECT JobId,PayloadHash FROM HMS.HotelSyncJobs WITH(UPDLOCK,HOLDLOCK) WHERE IdempotencyHash=@key",("@key",key)))
        {
            cmd.Transaction=(SqlTransaction)tx; using var r=await cmd.ExecuteReaderAsync(ct);
            if(await r.ReadAsync(ct)){if(r.GetString(1)!=hash)throw new InvalidOperationException("Idempotency key already belongs to a different request.");return r.GetGuid(0);}
        }
        using(var cmd=HotelReportDb.Command(c,"INSERT HMS.HotelSyncJobs(JobId,IdempotencyHash,PayloadHash,Mode,Status,BatchSize,MaxItems,Actor,CompanyId) VALUES(@id,@key,@hash,@mode,'Queued',@batch,@max,@actor,@company)",("@id",id),("@key",key),("@hash",hash),("@mode",request.Mode),("@batch",request.BatchSize),("@max",request.MaxItems),("@actor",actor),("@company",company)))
        {cmd.Transaction=(SqlTransaction)tx;await cmd.ExecuteNonQueryAsync(ct);}
        var sql=request.Mode switch
        {
            "hotelMaster" => "INSERT HMS.HotelSyncJobItems(JobId,ItemKey) SELECT TOP(@max) @id,City_Id FROM HMS.Cities WHERE City_Id IN(SELECT TRY_CAST(value AS int) FROM STRING_SPLIT(@cities,',')) ORDER BY City_Id",
            "pendingDetails" when request.HotelCodes.Count > 0 => """
INSERT HMS.HotelSyncJobItems(JobId,ItemKey)
SELECT TOP(@max) @id,h.HotelCode
FROM STRING_SPLIT(@hotels,',') codes
JOIN HMS.Hotels h ON h.HotelCode=TRY_CAST(codes.value AS bigint)
LEFT JOIN HMS.HotelSyncState s ON s.HotelCode=h.HotelCode
WHERE ISNULL(h.Detail_Updated,0)=0
AND ISNULL(s.ConsecutiveFailures,0)<3
AND (s.NextRetryUtc IS NULL OR s.NextRetryUtc<=SYSUTCDATETIME())
AND (@cities='' OR h.City_ID IN(SELECT TRY_CAST(value AS int) FROM STRING_SPLIT(@cities,',')))
ORDER BY h.HotelCode
""",
            "pendingDetails" => """
INSERT HMS.HotelSyncJobItems(JobId,ItemKey)
SELECT TOP(@max) @id,h.HotelCode
FROM HMS.Hotels h LEFT JOIN HMS.HotelSyncState s ON s.HotelCode=h.HotelCode
WHERE ISNULL(h.Detail_Updated,0)=0
AND ISNULL(s.ConsecutiveFailures,0)<3
AND (s.NextRetryUtc IS NULL OR s.NextRetryUtc<=SYSUTCDATETIME())
AND h.City_ID IN(SELECT TRY_CAST(value AS int) FROM STRING_SPLIT(@cities,','))
ORDER BY h.HotelCode
""",
            _ => HotelSyncReports.Rows+$" INSERT HMS.HotelSyncJobItems(JobId,ItemKey) SELECT TOP(@max) @id,HotelCode FROM H WHERE {HotelSyncReports.Predicate(request.Mode)} AND RetryEligible=1 AND (@cities='' OR CityId IN(SELECT TRY_CAST(value AS int) FROM STRING_SPLIT(@cities,','))) AND (@hotels='' OR HotelCode IN(SELECT TRY_CAST(value AS bigint) FROM STRING_SPLIT(@hotels,','))) ORDER BY HotelCode"
        };
        using(var cmd=HotelReportDb.Command(c,sql,("@max",request.MaxItems),("@id",id),("@cities",cities),("@hotels",hotels))) {cmd.Transaction=(SqlTransaction)tx;await cmd.ExecuteNonQueryAsync(ct);}
        using(var cmd=HotelReportDb.Command(c,"UPDATE HMS.HotelSyncJobs SET Status='Completed' WHERE JobId=@id AND NOT EXISTS(SELECT 1 FROM HMS.HotelSyncJobItems WHERE JobId=@id)",("@id",id))){cmd.Transaction=(SqlTransaction)tx;await cmd.ExecuteNonQueryAsync(ct);}
        await tx.CommitAsync(ct);return id;
    }
    const string Projection="""
SELECT j.JobId jobId,j.Mode mode,j.Status status,j.BatchSize batchSize,j.MaxItems maxItems,j.CreatedUtc createdUtc,j.UpdatedUtc updatedUtc,j.Actor actor,j.CompanyId companyId,
COUNT(i.ItemKey) requested,
SUM(CASE WHEN i.Status IN('Succeeded','Failed','Skipped') THEN 1 ELSE 0 END) processed,
SUM(CASE WHEN i.Status='Succeeded' THEN 1 ELSE 0 END) succeeded,
SUM(CASE WHEN i.Status='Failed' THEN 1 ELSE 0 END) failed,
SUM(CASE WHEN i.Status='Skipped' THEN 1 ELSE 0 END) skipped,
SUM(CASE WHEN i.Status='Running' THEN 1 ELSE 0 END) inFlight,
SUM(CASE WHEN i.Status='Pending' THEN 1 ELSE 0 END) pending,
SUM(CASE WHEN i.Status='Cancelled' THEN 1 ELSE 0 END) cancelled,
COALESCE(SUM(i.ImagesRecovered),0) imagesRecovered
FROM HMS.HotelSyncJobs j LEFT JOIN HMS.HotelSyncJobItems i ON i.JobId=j.JobId
""";
    const string Group=" GROUP BY j.JobId,j.Mode,j.Status,j.BatchSize,j.MaxItems,j.CreatedUtc,j.UpdatedUtc,j.Actor,j.CompanyId ";
    public async Task<object?> Get(Guid id,CancellationToken ct)
    {
        var rows=await db.Query(Projection+" WHERE j.JobId=@id "+Group,ct,("@id",id));if(rows.Count==0)return null;
        rows[0]["failures"]=await db.Query("SELECT TOP(100) ItemKey itemKey,FailureCode failureCode,FailureMessage message,AttemptCount attemptCount,NextRetryUtc nextRetryUtc FROM HMS.HotelSyncJobItems WHERE JobId=@id AND FailureCode IS NOT NULL ORDER BY ItemKey",ct,("@id",id));return rows[0];
    }
    public async Task<object> List(int page,int pageSize,CancellationToken ct)
    {
        var items=await db.Query(Projection+Group+" ORDER BY j.CreatedUtc DESC,j.JobId OFFSET @offset ROWS FETCH NEXT @take ROWS ONLY",ct,("@offset",(page-1)*pageSize),("@take",pageSize));
        var count=await db.Query("SELECT COUNT(*) n FROM HMS.HotelSyncJobs",ct);var total=Convert.ToInt32(count[0]["n"]);
        return new {items,totalCount=total,page,pageSize,hasMore=(long)page*pageSize<total};
    }
    public async Task<object?> Control(Guid id,string action,CancellationToken ct)
    {
        var target=action switch {"pause"=>"Paused","resume"=>"Queued","cancel"=>"Cancelling",_=>throw new ArgumentException("Invalid action.")};
        await db.Execute("""
UPDATE HMS.HotelSyncJobs SET Status=@status,UpdatedUtc=SYSUTCDATETIME()
WHERE JobId=@id AND Status IN ('Queued','Running','Paused') AND (@status<>'Queued' OR Status='Paused');
UPDATE i SET Status='Cancelled' FROM HMS.HotelSyncJobItems i JOIN HMS.HotelSyncJobs j ON i.JobId=j.JobId
WHERE j.JobId=@id AND j.Status='Cancelling' AND i.Status='Pending';
UPDATE HMS.HotelSyncJobs SET Status='Cancelled' WHERE JobId=@id AND Status='Cancelling' AND NOT EXISTS(SELECT 1 FROM HMS.HotelSyncJobItems WHERE JobId=@id AND Status='Running');
""",ct,("@id",id),("@status",target));return await Get(id,ct);
    }
    public async Task<Dictionary<string,object?>?> Claim(CancellationToken ct)
    {
        // Atomic claim; expired leases recover after a process crash. Hotel-level SQL lock prevents overlap.
        var rows=await db.Query("""
SET XACT_ABORT ON; BEGIN TRANSACTION;
UPDATE i SET Status=CASE WHEN j.Status='Cancelling' THEN 'Cancelled' ELSE 'Pending' END,LeaseToken=NULL,LeaseUntilUtc=NULL
FROM HMS.HotelSyncJobItems i JOIN HMS.HotelSyncJobs j ON i.JobId=j.JobId
WHERE i.Status='Running' AND i.LeaseUntilUtc<SYSUTCDATETIME();
UPDATE j SET Status=CASE WHEN j.Status='Cancelling' THEN 'Cancelled' ELSE 'Completed' END,UpdatedUtc=SYSUTCDATETIME()
FROM HMS.HotelSyncJobs j WHERE j.Status IN('Queued','Running','Cancelling')
AND NOT EXISTS(SELECT 1 FROM HMS.HotelSyncJobItems i WHERE i.JobId=j.JobId AND i.Status IN('Pending','Running'));
DECLARE @job uniqueidentifier,@key bigint,@mode varchar(24),@token uniqueidentifier=NEWID();
SELECT TOP(1) @job=i.JobId,@key=i.ItemKey,@mode=j.Mode
FROM HMS.HotelSyncJobItems i WITH(UPDLOCK,READPAST,ROWLOCK) JOIN HMS.HotelSyncJobs j WITH(UPDLOCK,READPAST) ON i.JobId=j.JobId
WHERE j.Status IN('Queued','Running') AND i.Status='Pending' AND (i.NextRetryUtc IS NULL OR i.NextRetryUtc<=SYSUTCDATETIME())
ORDER BY j.CreatedUtc,i.ItemKey;
UPDATE HMS.HotelSyncJobItems SET Status='Running',LeaseToken=@token,LeaseUntilUtc=DATEADD(minute,5,SYSUTCDATETIME()),AttemptCount=AttemptCount+1 WHERE JobId=@job AND ItemKey=@key;
UPDATE HMS.HotelSyncJobs SET Status='Running',UpdatedUtc=SYSUTCDATETIME() WHERE JobId=@job;
COMMIT;
SELECT @job jobId,@key itemKey,@mode mode,@token token WHERE @job IS NOT NULL;
""",ct);return rows.FirstOrDefault();
    }
    public Task Finish(Guid id,long key,Guid token,HotelSyncOutcome result,CancellationToken ct)=>db.Execute("""
UPDATE i SET Status=CASE WHEN ( @failed=1 OR @code IN('SYNC_IN_PROGRESS','RETRY_LATER')) AND i.AttemptCount<3 AND j.Status<>'Cancelling' THEN 'Pending'
WHEN @failed=1 THEN 'Failed' WHEN @skipped=1 THEN 'Skipped' ELSE 'Succeeded' END,
FailureCode=@code,FailureMessage=@message,ImagesRecovered=@images,
NextRetryUtc=CASE WHEN @retry IS NULL THEN NULL ELSE DATEADD(second,TRY_CONVERT(int,@retry),SYSUTCDATETIME()) END,LeaseToken=NULL,LeaseUntilUtc=NULL
FROM HMS.HotelSyncJobItems i JOIN HMS.HotelSyncJobs j ON i.JobId=j.JobId
WHERE i.JobId=@id AND i.ItemKey=@key AND i.LeaseToken=@token;
UPDATE HMS.HotelSyncJobs SET UpdatedUtc=SYSUTCDATETIME() WHERE JobId=@id;
""",ct,("@id",id),("@key",key),("@token",token),("@failed",result.Failed),("@skipped",result.Skipped),("@code",result.FailureCode),("@message",result.FailureCode==null?null:HotelReportDb.FailureMessage(result.FailureCode)),("@images",result.ImagesRecovered),("@retry",result.RetryAfterSeconds));
}

public sealed class HotelSyncWorker(IServiceScopeFactory scopes,IConfiguration configuration,ILogger<HotelSyncWorker> logger):BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if(!configuration.GetValue<bool>("HotelReports:WorkerEnabled")) return;
        var workerCount=Math.Clamp(configuration.GetValue<int?>("HotelReports:WorkerConcurrency")??3,1,8);
        await Task.WhenAll(Enumerable.Range(0,workerCount).Select(worker=>RunWorkerAsync(worker+1,stoppingToken)));
    }

    private async Task RunWorkerAsync(int workerNumber,CancellationToken stoppingToken)
    {
        while(!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope=scopes.CreateScope();var jobs=scope.ServiceProvider.GetRequiredService<HotelSyncJobs>();
                var item=await jobs.Claim(stoppingToken);
                if(item!=null)
                {
                    HotelSyncOutcome result;var key=Convert.ToInt64(item["itemKey"]);
                    try
                    {
                        if((string)item["mode"]! == "hotelMaster")
                            result=await scope.ServiceProvider.GetRequiredService<HotelSyncOperations>().Master((int)key,stoppingToken);
                        else result=await scope.ServiceProvider.GetRequiredService<HotelDetailSyncService>().RunTrackedAsync(key,(string)item["mode"]!,stoppingToken);
                    }
                    catch(Exception ex){result=new(){Processed=1,Failed=1,FailureCode=HotelReportDb.SafeFailure(ex),RetryAfterSeconds=60};}
                    await jobs.Finish((Guid)item["jobId"]!,key,(Guid)item["token"]!,result,CancellationToken.None);
                }
            }
            catch(OperationCanceledException) when(stoppingToken.IsCancellationRequested){return;}
            catch(Exception ex){logger.LogWarning(ex,"Hotel sync worker {WorkerNumber} could not process a job; will retry.",workerNumber);}
            try{await Task.Delay(TimeSpan.FromSeconds(Math.Max(1,configuration.GetValue<int?>("HotelReports:RequestIntervalSeconds")??2)),stoppingToken);}catch(OperationCanceledException){break;}
        }
    }
}
