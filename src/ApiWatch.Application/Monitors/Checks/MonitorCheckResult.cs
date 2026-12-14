namespace ApiWatch.Application.Monitors.Checks
{
    public sealed record MonitorCheckResult(
        DateTimeOffset StartedAt,
        int DurationMs,
        int? StatusCode,
        bool IsSuccess,
        string? ErrorMessage);
}