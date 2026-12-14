using ApiWatch.Application.Monitors.Checks;

namespace ApiWatch.Worker
{
    public sealed class MonitorSchedulerWorker : BackgroundService
    {
        private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(5);
        private const int BatchSize = 50;

        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<MonitorSchedulerWorker> _logger;

        public MonitorSchedulerWorker(IServiceScopeFactory scopeFactory, ILogger<MonitorSchedulerWorker> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Monitor scheduler başladı. Tur aralığı: {PollInterval}", PollInterval);

            using var timer = new PeriodicTimer(PollInterval);

            do
            {
                await RunOnceAsync(stoppingToken);
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }

        private async Task RunOnceAsync(CancellationToken stoppingToken)
        {
            try
            {
                await using var scope = _scopeFactory.CreateAsyncScope();
                var processor = scope.ServiceProvider.GetRequiredService<IDueMonitorProcessor>();

                var processedCount = await processor.ProcessDueMonitorsAsync(BatchSize, stoppingToken);

                if (processedCount > 0)
                {
                    _logger.LogInformation("Tur tamamlandı, {Count} monitör kontrol edildi.", processedCount);
                }
            }
            catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogError(exception, "Monitör kontrol turu başarısız oldu, bir sonraki turda tekrar denenecek.");
            }
        }
    }
}