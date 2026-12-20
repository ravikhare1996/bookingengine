using WebApi.Models.HotelAPi;

namespace WebApi.Services;

// Scheduling is opt-in and scoped to configured cities; it never enables
// supplier-wide background traffic merely because the application restarted.
public sealed class HotelStaticRefreshWorker(IServiceScopeFactory scopes, IConfiguration configuration,
    ILogger<HotelStaticRefreshWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!configuration.GetValue<bool>("HotelReports:StaticRefreshEnabled")) return;
        var cities = configuration.GetSection("HotelReports:StaticRefreshCityIds").Get<int[]>()?.Distinct().Order().ToArray() ?? [];
        if (!configuration.GetValue<bool>("HotelReports:WorkerEnabled") || cities.Length is < 1 or > 1000 || cities.Any(c => c <= 0))
        {
            logger.LogError("Hotel static refresh requires WorkerEnabled and 1–1000 valid StaticRefreshCityIds.");
            return;
        }
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = scopes.CreateScope();
                var jobs = scope.ServiceProvider.GetRequiredService<HotelSyncJobs>();
                var now = DateTimeOffset.UtcNow;
                var period = now.ToUnixTimeSeconds() / (15 * 24 * 60 * 60);
                var limit = Math.Clamp(configuration.GetValue<int?>("HotelReports:StaticRefreshMaxItemsPerCity") ?? 10000, 1, 100000);
                foreach (var city in cities)
                {
                    // Job keys are durable across restarts and multiple API instances.
                    await jobs.Create(new HotelSyncJobRequest { Mode = "hotelMaster", CityIds = [city], MaxItems = 1,
                        IdempotencyKey = $"static-master-{city}-{period}" }, "static-refresh", null, stoppingToken);
                    foreach (var mode in new[] { "staleDetails", "pendingDetails" })
                        await jobs.Create(new HotelSyncJobRequest { Mode = mode, CityIds = [city], MaxItems = limit,
                            IdempotencyKey = $"static-{mode}-{city}-{now:yyyyMMdd}" }, "static-refresh", null, stoppingToken);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { return; }
            catch (Exception ex) { logger.LogError(ex, "Hotel recurring static refresh could not enqueue jobs; retrying next hour."); }
            try { await Task.Delay(TimeSpan.FromHours(1), stoppingToken); }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { return; }
        }
    }
}
