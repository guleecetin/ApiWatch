namespace ApiWatch.Application.Monitors.Dtos
{
    public sealed record MonitorExecutionResponse(
        Guid Id,
        DateTimeOffset StartedAt,
        int DurationMs,
        int? StatusCode,
        bool IsSuccess,
        string? ErrorMessage);
}