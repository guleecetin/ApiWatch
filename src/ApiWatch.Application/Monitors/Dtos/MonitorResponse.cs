using ApiWatch.Domain.Enums;

namespace ApiWatch.Application.Monitors.Dtos
{
    public sealed record MonitorResponse
     (
        Guid Id,
        string Name,
        string Url,
        HttpMethodType Method,
        int IntervalSeconds,
        int TimeoutMs,
        bool Enabled,
        DateTimeOffset NextRunAt,
        DateTimeOffset CreatedAt,
        IReadOnlyList<AssertionResponse> Assertions
        );
}
