using ApiWatch.Domain.Entities;

namespace ApiWatch.Application.Monitors.Checks
{
    public interface IMonitorChecker
    {
        Task<MonitorCheckResult> CheckAsync(ApiMonitor monitor, CancellationToken cancellationToken);
    }
}