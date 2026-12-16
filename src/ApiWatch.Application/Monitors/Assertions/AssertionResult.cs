namespace ApiWatch.Application.Monitors.Assertions
{
    public sealed record AssertionResult(bool Passed, string? FailureMessage)
    {
        public static AssertionResult Pass() => new(true, null);

        public static AssertionResult Fail(string message) => new(false, message);
    }
}