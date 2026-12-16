using ApiWatch.Domain.Entities;
using ApiWatch.Domain.Enums;

namespace ApiWatch.Application.Monitors.Assertions
{
    public interface IAssertionEvaluator
    {
        AssertionType Type { get; }

        AssertionResult Evaluate(MonitorAssertion assertion, AssertionContext context);
    }
}