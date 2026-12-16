using ApiWatch.Domain.Entities;

namespace ApiWatch.Application.Monitors.Assertions
{
    public interface IAssertionEngine
    {
        IReadOnlyList<AssertionResult> Evaluate(IEnumerable<MonitorAssertion> assertions, AssertionContext context);
    }
}