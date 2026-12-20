using Microsoft.Extensions.Configuration;
using WebApi.Models.HotelAPi;
using WebApi.Services;

static void Check(bool value,string message)
{
    if(!value) throw new Exception(message);
    Console.WriteLine("PASS: "+message);
}

var root=Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,"../../../../../"));
var configuration=new ConfigurationBuilder().SetBasePath(Path.Combine(root,"WebApi"))
    .AddJsonFile("appsettings.json").AddJsonFile("appsettings.Local.json",true).AddEnvironmentVariables().Build();
var db=new HotelReportDb(configuration);
var reports=new HotelSyncReports(db);
var cities=await reports.Cities(new(){CityIds=[418069,115936]},default);
Check(cities.Count==2,"city filter returns Delhi NCR and Dubai only");
foreach(var city in cities)
{
    var hotels=Convert.ToInt32(city["hotelCount"]);
    var synced=Convert.ToInt32(city["detailsSynced"]);
    var pending=Convert.ToInt32(city["detailsPending"]);
    var withImages=Convert.ToInt32(city["hotelsWithImages"]);
    var withoutImages=Convert.ToInt32(city["hotelsWithoutImages"]);
    Check(hotels==synced+pending,"detail counts are one-row-per-hotel");
    Check(hotels==withImages+withoutImages,"image counts are one-row-per-hotel");
    var cityId=Convert.ToInt32(city["cityId"]);
    var recordedFailures=await db.Query("""
SELECT CASE WHEN COUNT(S.AttemptCount)>0 THEN SUM(CASE WHEN S.DetailStatus='failed' THEN 1 ELSE 0 END) END detailsFailed
FROM HMS.Hotels H LEFT JOIN HMS.HotelSyncState S ON S.HotelCode=H.HotelCode
WHERE H.City_ID=@city
""",default,("@city",cityId));
    var expectedFailures=recordedFailures[0]["detailsFailed"];
    var reportedFailures=city["detailsFailed"];
    Check(expectedFailures is null ? reportedFailures is null : reportedFailures is not null && Convert.ToInt32(reportedFailures)==Convert.ToInt32(expectedFailures),"failure count remains null without sync history and matches recorded history when known");
}
var first=System.Text.Json.JsonSerializer.SerializeToElement(await reports.Hotels(new(){CityId=418069,Page=1,PageSize=2},default));
var second=System.Text.Json.JsonSerializer.SerializeToElement(await reports.Hotels(new(){CityId=418069,Page=2,PageSize=2},default));
var firstIds=first.GetProperty("items").EnumerateArray().Select(x=>x.GetProperty("hotelCode").GetInt64());
var secondIds=second.GetProperty("items").EnumerateArray().Select(x=>x.GetProperty("hotelCode").GetInt64());
Check(!firstIds.Intersect(secondIds).Any(),"stable pagination does not duplicate hotel rows");
var jobs=new HotelSyncJobs(db);
var jobRequest=new HotelSyncJobRequest{Mode="pendingDetails",CityIds=[418069],BatchSize=1,MaxItems=1,IdempotencyKey="report-check-"+Guid.NewGuid()};
Guid jobId=default;
try
{
    jobId=await jobs.Create(jobRequest,"test",null,default);
    var replay=await jobs.Create(jobRequest,"test",null,default);
    Check(jobId==replay,"durable job idempotency returns the original job");
    var job=await jobs.Get(jobId,default);
    Check(job!=null,"durable job progress is readable");
    await jobs.Control(jobId,"cancel",default);
}
finally
{
    if(jobId!=default)
    {
        await db.Execute("DELETE FROM HMS.HotelSyncJobItems WHERE JobId=@id",default,("@id",jobId));
        await db.Execute("DELETE FROM HMS.HotelSyncJobs WHERE JobId=@id",default,("@id",jobId));
    }
}
var range=new HotelBookingReportRequest{FromDate=new(2026,9,1),ToDate=new(2026,9,27)}.UtcRange();
Check(range.From==new DateTime(2026,9,1,0,0,0,DateTimeKind.Utc) && range.Until==new DateTime(2026,9,28,0,0,0,DateTimeKind.Utc),"inclusive end date uses exclusive next-day UTC boundary");
try { new HotelBookingReportRequest{FromDate=new(2026,9,28),ToDate=new(2026,9,27)}.UtcRange(); throw new Exception("invalid range accepted"); }
catch(ArgumentException){Console.WriteLine("PASS: reversed date range rejected");}
Console.WriteLine("Hotel report checks passed.");
