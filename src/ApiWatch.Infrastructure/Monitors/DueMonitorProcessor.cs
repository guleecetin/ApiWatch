using ApiWatch.Application.Monitors.Checks;
using ApiWatch.Domain.Entities;
using ApiWatch.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ApiWatch.Infrastructure.Monitors
{
    public sealed class DueMonitorProcessor : IDueMonitorProcessor
    {
        private readonly ApiWatchDbContext _db;
        private readonly IMonitorChecker _checker;
        private readonly TimeProvider _timeProvider;
        private readonly ILogger<DueMonitorProcessor> _logger;

        public DueMonitorProcessor(
            ApiWatchDbContext db,
            IMonitorChecker checker,
            TimeProvider timeProvider,
            ILogger<DueMonitorProcessor> logger)
        {
            _db = db;
            _checker = checker;
            _timeProvider = timeProvider;
            _logger = logger;
        }

        public async Task<int> ProcessDueMonitorsAsync(int batchSize, CancellationToken cancellationToken)
        {
            var now = _timeProvider.GetUtcNow();

            var dueMonitors = await _db.Monitors
                .Where(m => m.Enabled && m.NextRunAt <= now)
                .OrderBy(m => m.NextRunAt)
                .Take(batchSize)
                .ToListAsync(cancellationToken);

            foreach (var monitor in dueMonitors)
            {
                var result = await _checker.CheckAsync(monitor, cancellationToken);

                _db.Executions.Add(new MonitorExecution
                {
                    Id = Guid.CreateVersion7(),
                    MonitorId = monitor.Id,
                    StartedAt = result.StartedAt,
                    DurationMs = result.DurationMs,
                    StatusCode = result.StatusCode,
                    IsSuccess = result.IsSuccess,
                    ErrorMessage = result.ErrorMessage
                });

                monitor.NextRunAt = result.StartedAt.AddSeconds(monitor.IntervalSeconds);

                await _db.SaveChangesAsync(cancellationToken);

                _logger.LogInformation(
                    "Monitör kontrol edildi: {MonitorName} → {StatusCode}, {DurationMs} ms, başarılı: {IsSuccess}",
                    monitor.Name,
                    result.StatusCode,
                    result.DurationMs,
                    result.IsSuccess);
            }

            return dueMonitors.Count;
        }
    }
}