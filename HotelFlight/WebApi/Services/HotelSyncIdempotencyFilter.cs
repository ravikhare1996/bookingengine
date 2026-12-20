using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
namespace WebApi.Services;

public sealed class HotelSyncIdempotencyFilter(HotelReportDb db):IAsyncActionFilter
{
    static string Hash(string s)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s)));
    public async Task OnActionExecutionAsync(ActionExecutingContext context,ActionExecutionDelegate next)
    {
        var request=context.HttpContext.Request;
        var key=request.Headers["Idempotency-Key"].ToString();
        if(string.IsNullOrWhiteSpace(key)){await next();return;}
        if(key.Length>150){context.Result=new BadRequestObjectResult(new {message="Idempotency-Key maximum length is 150."});return;}
        var hash=Hash(key);var payload=Hash(request.Path+"?"+string.Join('&',request.Query.OrderBy(x=>x.Key).Select(x=>x.Key+"="+x.Value)));
        await using var c=db.Connect(true);await c.OpenAsync(context.HttpContext.RequestAborted);
        using var gate=HotelReportDb.Command(c,"DECLARE @r int;EXEC @r=sp_getapplock @Resource=@key,@LockMode='Exclusive',@LockOwner='Session',@LockTimeout=0;SELECT @r",("@key","sync-http:"+hash));
        if(Convert.ToInt32(await gate.ExecuteScalarAsync())<0){context.Result=new ConflictObjectResult(new {failureCode="SYNC_IN_PROGRESS",retryAfterSeconds=10});return;}
        using(var cmd=HotelReportDb.Command(c,"SELECT PayloadHash,StatusCode,ResultJson FROM HMS.HotelSyncHttpRequests WHERE RequestKey=@key",("@key",hash)))
        using(var r=await cmd.ExecuteReaderAsync())
        {
            if(await r.ReadAsync())
            {
                if(r.GetString(0)!=payload)context.Result=new ConflictObjectResult(new {failureCode="IDEMPOTENCY_KEY_REUSED"});
                else context.Result=new ContentResult {StatusCode=r.GetInt32(1),ContentType="application/json",Content=r.GetString(2)};
                return;
            }
        }
        var executed=await next();
        if(executed.Exception==null && executed.Result is ObjectResult result)
        {
            var json=JsonSerializer.Serialize(result.Value,new JsonSerializerOptions(JsonSerializerDefaults.Web));
            using var save=HotelReportDb.Command(c,"INSERT HMS.HotelSyncHttpRequests(RequestKey,PayloadHash,StatusCode,ResultJson) VALUES(@key,@payload,@status,@json)",("@key",hash),("@payload",payload),("@status",result.StatusCode??200),("@json",json));
            await save.ExecuteNonQueryAsync();
        }
    }
}

