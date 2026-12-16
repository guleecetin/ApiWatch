using ApiWatch.Domain.Entities;
using ApiWatch.Domain.Enums;

namespace ApiWatch.Application.Monitors.Assertions.Evaluators
{
    public sealed class StatusCodeAssertionEvaluator : IAssertionEvaluator
    {
        public AssertionType Type => AssertionType.StatusCode;

        public AssertionResult Evaluate(MonitorAssertion assertion, AssertionContext context)
        {
            if (context.StatusCode is null)
            {
                return AssertionResult.Fail("Siteden cevap gelmediği için status kodu kontrol edilemedi.");
            }

            if (!AssertionComparer.TryParseNumber(assertion.ExpectedValue, out var expected))
            {
                return AssertionResult.Fail($"Beklenen status değeri sayı değil: '{assertion.ExpectedValue}'.");
            }

            var actual = context.StatusCode.Value;

            return AssertionComparer.Compare(actual, assertion.Operator, expected)
                ? AssertionResult.Pass()
                : AssertionResult.Fail($"Status kodu kuralı tutmadı ({AssertionComparer.Describe(assertion.Operator)}: {expected}), gelen: {actual}.");
        }
    }
}