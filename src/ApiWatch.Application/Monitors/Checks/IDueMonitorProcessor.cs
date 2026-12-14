namespace ApiWatch.Application.Monitors.Checks
{
    public interface IDueMonitorProcessor
    {
        Task<int> ProcessDueMonitorsAsync(int batchSize, CancellationToken cancellationToken);
    }
}