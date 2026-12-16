using System.Text.Json;
using ApiWatch.Domain.Entities;
using ApiWatch.Domain.Enums;

namespace ApiWatch.Application.Monitors.Assertions.Evaluators
{
    public sealed class JsonPathAssertionEvaluator : IAssertionEvaluator
    {
        public AssertionType Type => AssertionType.JsonPath;

        public AssertionResult Evaluate(MonitorAssertion assertion, AssertionContext context)
        {
            if (string.IsNullOrWhiteSpace(context.Body))
            {
                return AssertionResult.Fail("Cevabın içi boş, JSON kuralı kontrol edilemedi.");
            }

            if (string.IsNullOrWhiteSpace(assertion.JsonPath))
            {
                return AssertionResult.Fail("JSON kuralında yol (JsonPath) yazılmamış.");
            }

            JsonDocument document;

            try
            {
                document = JsonDocument.Parse(context.Body);
            }
            catch (JsonException)
            {
                return AssertionResult.Fail("Cevap geçerli bir JSON değil.");
            }

            using (document)
            {
                if (!JsonPathNavigator.TryFind(document.RootElement, assertion.JsonPath, out var value))
                {
                    return AssertionResult.Fail($"JSON'da '{assertion.JsonPath}' bulunamadı.");
                }

                return value.ValueKind switch
                {
                    JsonValueKind.Number => CompareNumber(assertion, value),
                    JsonValueKind.String => CompareText(assertion, value.GetString() ?? string.Empty),
                    JsonValueKind.True or JsonValueKind.False or JsonValueKind.Null => CompareText(assertion, value.GetRawText()),
                    _ => AssertionResult.Fail($"'{assertion.JsonPath}' bir obje ya da liste, tek bir değerle karşılaştırılamaz.")
                };
            }
        }

        private static AssertionResult CompareNumber(MonitorAssertion assertion, JsonElement value)
        {
            if (!value.TryGetDecimal(out var actual))
            {
                return AssertionResult.Fail($"'{assertion.JsonPath}' değeri sayı olarak okunamadı.");
            }

            if (!AssertionComparer.TryParseNumber(assertion.ExpectedValue, out var expected))
            {
                return AssertionResult.Fail($"'{assertion.JsonPath}' bir sayı, ama beklenen değer sayı değil: '{assertion.ExpectedValue}'.");
            }

            return AssertionComparer.Compare(actual, assertion.Operator, expected)
                ? AssertionResult.Pass()
                : AssertionResult.Fail($"'{assertion.JsonPath}' kuralı tutmadı ({AssertionComparer.Describe(assertion.Operator)}: {expected}), gelen: {actual}.");
        }

        private static AssertionResult CompareText(MonitorAssertion assertion, string actual)
        {
            if (assertion.Operator is AssertionOperator.GreaterThan or AssertionOperator.LessThan)
            {
                return AssertionResult.Fail($"'{assertion.JsonPath}' bir yazı. Yazılarda sadece eşit / eşit değil karşılaştırması yapılabilir.");
            }

            return AssertionComparer.Compare(actual, assertion.Operator, assertion.ExpectedValue)
                ? AssertionResult.Pass()
                : AssertionResult.Fail($"'{assertion.JsonPath}' kuralı tutmadı ({AssertionComparer.Describe(assertion.Operator)}: '{assertion.ExpectedValue}'), gelen: '{actual}'.");
        }
    }
}