using Microsoft.AspNetCore.Mvc;
using WebApi.Services;

namespace WebApi.Controllers.HotelAPi
{
    [ApiController]
    [Route("api/admin/master-sync")]
    public class MasterSyncController : ControllerBase
    {
        private readonly MasterDataSyncService _sync; private readonly HotelSyncOperations _operations; private readonly HotelDetailSyncService _details;

        public MasterSyncController(MasterDataSyncService sync, HotelSyncOperations operations, HotelDetailSyncService details)
        {
            _sync = sync; _operations=operations; _details=details;
        }

        [HttpPost("SyncAll")]
        public async Task<IActionResult> SyncAll()
        {
            await _sync.SyncAllAsync();
            return Ok("All master data synced");
        }

        [HttpPost("SyncCountries")]
        public async Task<IActionResult> SyncCountries()
        {
            await _sync.SyncCountriesAsync();
            return Ok("Countries synced");
        }
        [HttpPost("SyncCities")]
        public async Task<IActionResult> SyncCities()
        {
            await _sync.SyncCitiesAsync();
            return Ok("Cities synced");
        }
        [HttpPost("SyncHotels")]
        public async Task<IActionResult> SyncHotels()
        {
            await _sync.SyncHotelsAsync();
            return Ok("Hotels synced");
        }

        [ServiceFilter(typeof(HotelSyncIdempotencyFilter))] [HttpPost("SyncHotelsForCity")]
        public async Task<IActionResult> SyncHotels([FromQuery] int City_Id)
        {
            if(City_Id<=0)return BadRequest("City_Id must be positive."); return Ok(await _operations.Master(City_Id,HttpContext.RequestAborted));
        }

        [ServiceFilter(typeof(HotelSyncIdempotencyFilter))] [HttpPost("SyncHotelsDetailsAsync")]
        public async Task<IActionResult> SyncHotelsDetailsAsync([FromQuery] long HotelCode)
        {
            if(HotelCode<=0)return BadRequest("HotelCode must be positive."); return Ok(await _details.RunTrackedAsync(HotelCode,"pendingDetails",HttpContext.RequestAborted));
        }

        [ServiceFilter(typeof(HotelSyncIdempotencyFilter))] [HttpPost("SyncHotelDetailsForCity")]
        public async Task<IActionResult> SyncHotelDetailsForCity([FromQuery] int cityId, [FromQuery] int take = 25, [FromQuery] string mode = "pendingDetails", CancellationToken cancellationToken = default)
        {
            if (cityId <= 0 || take is < 1 or > 100)
                return BadRequest("cityId must be positive and take must be between 1 and 100.");
            try { return Ok(await _operations.Batch(cityId, take, mode, cancellationToken)); } catch(ArgumentException ex) { return BadRequest(ex.Message); }
        }

        [HttpPost("SyncAllHotelsDetailsAsync")]
        public async Task<IActionResult> SyncAllHotelsDetailsAsync()
        {
            await _sync.SyncAllHotelsDetailsAsync();
            return Ok("All Hotels details synced");
        }

    }

}


