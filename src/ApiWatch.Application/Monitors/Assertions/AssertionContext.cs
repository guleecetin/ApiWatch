namespace ApiWatch.Application.Monitors.Assertions
{
    public sealed record AssertionContext(int? StatusCode, int DurationMs, string? Body);
}