using System.Globalization;
using ApiWatch.Domain.Enums;

namespace ApiWatch.Application.Monitors.Assertions
{
    public static class AssertionComparer
    {
        public static bool Compare(decimal actual, AssertionOperator op, decimal expected) => op switch
        {
            AssertionOperator.Equals => actual == expected,
            AssertionOperator.NotEquals => actual != expected,
            AssertionOperator.GreaterThan => actual > expected,
            AssertionOperator.LessThan => actual < expected,
            _ => false
        };

        public static bool Compare(string actual, AssertionOperator op, string expected) => op switch
        {
            AssertionOperator.Equals => string.Equals(actual, expected, StringComparison.Ordinal),
            AssertionOperator.NotEquals => !string.Equals(actual, expected, StringComparison.Ordinal),
            _ => false
        };

        public static bool TryParseNumber(string value, out decimal number) =>
            decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out number);

        public static string Describe(AssertionOperator op) => op switch
        {
            AssertionOperator.Equals => "eşit olmalı",
            AssertionOperator.NotEquals => "eşit olmamalı",
            AssertionOperator.GreaterThan => "büyük olmalı",
            AssertionOperator.LessThan => "küçük olmalı",
            _ => op.ToString()
        };
    }
}