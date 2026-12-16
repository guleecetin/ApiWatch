using ApiWatch.Domain.Entities;
using ApiWatch.Domain.Enums;

namespace ApiWatch.Application.Monitors.Assertions.Evaluators
{
    public sealed class ResponseTimeAssertionEvaluator : IAssertionEvaluator
    {
        public AssertionType Type => AssertionType.ResponseTime;

        public AssertionResult Evaluate(MonitorAssertion assertion, AssertionContext context)
        {
            if (!AssertionComparer.TryParseNumber(assertion.ExpectedValue, out var expected))
            {
                return AssertionResult.Fail($"Beklenen süre değeri sayı değil: '{assertion.ExpectedValue}'.");
            }

            var actual = context.DurationMs;

            return AssertionComparer.Compare(actual, assertion.Operator, expected)
                ? AssertionResult.Pass()
                : AssertionResult.Fail($"Süre kuralı tutmadı ({AssertionComparer.Describe(assertion.Operator)}: {expected} ms), gelen: {actual} ms.");
        }
    }
}