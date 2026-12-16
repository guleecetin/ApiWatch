using ApiWatch.Domain.Entities;
using ApiWatch.Domain.Enums;

namespace ApiWatch.Application.Monitors.Assertions
{
    public sealed class AssertionEngine : IAssertionEngine
    {
        private readonly Dictionary<AssertionType, IAssertionEvaluator> _evaluators;

        public AssertionEngine(IEnumerable<IAssertionEvaluator> evaluators)
        {
            _evaluators = evaluators.ToDictionary(e => e.Type);
        }

        public IReadOnlyList<AssertionResult> Evaluate(IEnumerable<MonitorAssertion> assertions, AssertionContext context)
        {
            var results = new List<AssertionResult>();

            foreach (var assertion in assertions)
            {
                if (!_evaluators.TryGetValue(assertion.Type, out var evaluator))
                {
                    results.Add(AssertionResult.Fail($"'{assertion.Type}' türü için bir uzman tanımlı değil."));
                    continue;
                }

                results.Add(evaluator.Evaluate(assertion, context));
            }

            return results;
        }
    }
}