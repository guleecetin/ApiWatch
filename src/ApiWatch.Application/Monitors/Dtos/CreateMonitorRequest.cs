using ApiWatch.Domain.Enums;

namespace ApiWatch.Application.Monitors.Dtos
{
    public sealed record CreateMonitorRequest
    (
        string Name,
        string Url,
        HttpMethodType Method,
        int IntervalSeconds,
        int TimeoutMs,
        IReadOnlyList<AssertionRequest>? Assertions
    );
}
