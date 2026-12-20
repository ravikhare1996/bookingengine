namespace WebApi.PriceHint
{
    public class HotelPriceHintUpdater : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<HotelPriceHintUpdater> _logger;

        public HotelPriceHintUpdater(
            IServiceScopeFactory scopeFactory,
            ILogger<HotelPriceHintUpdater> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("HotelPriceHintUpdater started");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var repo = scope.ServiceProvider.GetRequiredService<HotelPriceHintRepository>();
                    var updater = scope.ServiceProvider.GetRequiredService<PriceHintUpdateService>();

                    // 1️⃣ Get counts
                    var expiredCount = await repo.GetExpiredCountAsync();
                    var pendingHotels = await repo.GetHotelsNeedingUpdateAsync(batchSize: 1);
                    var pendingCount = pendingHotels.Count;

                    // 2️⃣ Decision logic
                    if (expiredCount > 100)
                    {
                        _logger.LogWarning(
                            "High expired backlog ({Expired}) → running immediately",
                            expiredCount);

                        await updater.UpdateOnceAsync();
                        continue; // no delay
                    }

                    if (expiredCount > 0)
                    {
                        _logger.LogInformation(
                            "Expired backlog ({Expired}) → short delay",
                            expiredCount);

                        await updater.UpdateOnceAsync();
                        await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
                        continue;
                    }

                    if (pendingCount > 0)
                    {
                        _logger.LogInformation(
                            "Pending hotels without expiry ({Pending}) → normal delay",
                            pendingCount);

                        await updater.UpdateOnceAsync();
                        await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
                        continue;
                    }

                    // 3️⃣ Nothing to do
                    _logger.LogInformation("No expired or pending hotels → sleeping longer");
                    await Task.Delay(TimeSpan.FromMinutes(10), stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Price hint updater failed");
                    await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
                }
            }
        }
    }

}
