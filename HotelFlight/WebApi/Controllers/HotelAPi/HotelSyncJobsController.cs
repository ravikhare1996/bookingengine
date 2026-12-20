using Microsoft.AspNetCore.Mvc;
using WebApi.Models.HotelAPi;
using WebApi.Services;
namespace WebApi.Controllers.HotelAPi;

[ApiController]
[Route("api/admin/master-sync")]
public sealed class HotelSyncJobsController(HotelSyncJobs jobs,HotelSyncReports reports):ControllerBase
{
    [HttpGet("hotels")]
    public async Task<IActionResult> Hotels([FromQuery] HotelSyncQuery query,CancellationToken ct)
    {try{return Ok(await reports.Hotels(query,ct));}catch(ArgumentException ex){return BadRequest(new {message=ex.Message});}}
    [HttpPost("jobs")]
    public async Task<IActionResult> Create(HotelSyncJobRequest request,CancellationToken ct)
    {
        try{var id=await jobs.Create(request,User.Identity?.IsAuthenticated==true?User.Identity.Name:null,null,ct);return AcceptedAtAction(nameof(Get),new {jobId=id},await jobs.Get(id,ct));}
        catch(ArgumentException ex){return BadRequest(new {message=ex.Message});}
        catch(InvalidOperationException ex){return Conflict(new {message=ex.Message});}
    }
    [HttpGet("jobs/{jobId:guid}")]
    public async Task<IActionResult> Get(Guid jobId,CancellationToken ct)=>await jobs.Get(jobId,ct) is {} job?Ok(job):NotFound();
    [HttpGet("jobs")]
    public async Task<IActionResult> List([FromQuery]int page=1,[FromQuery]int pageSize=50,CancellationToken ct=default)
    {if(page is <1 or >1000000||pageSize is <1 or >100)return BadRequest();return Ok(await jobs.List(page,pageSize,ct));}
    [HttpPost("jobs/{jobId:guid}/pause")]
    public Task<IActionResult> Pause(Guid jobId,CancellationToken ct)=>Control(jobId,"pause",ct);
    [HttpPost("jobs/{jobId:guid}/resume")]
    public Task<IActionResult> Resume(Guid jobId,CancellationToken ct)=>Control(jobId,"resume",ct);
    [HttpPost("jobs/{jobId:guid}/cancel")]
    public Task<IActionResult> Cancel(Guid jobId,CancellationToken ct)=>Control(jobId,"cancel",ct);
    async Task<IActionResult> Control(Guid id,string action,CancellationToken ct)=>await jobs.Control(id,action,ct) is {} job?Ok(job):NotFound();
}
