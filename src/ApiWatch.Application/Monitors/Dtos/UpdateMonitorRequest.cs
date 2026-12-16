using ApiWatch.Domain.Enums;

namespace ApiWatch.Application.Monitors.Dtos
{
    public sealed record UpdateMonitorRequest
    (
        string Name,
        string Url,
        HttpMethodType Method,
        int IntervalSeconds,
        int TimeoutMs,
        bool Enabled,
        IReadOnlyList<AssertionRequest>? Assertions
        );
   
}
