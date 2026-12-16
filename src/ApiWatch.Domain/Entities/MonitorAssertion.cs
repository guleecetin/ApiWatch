using ApiWatch.Domain.Enums;

namespace ApiWatch.Domain.Entities
{
    public class MonitorAssertion
    {
        public const int JsonPathMaxLength = 500;
        public const int ExpectedValueMaxLength = 500;

        public Guid Id { get; set; }
        public Guid MonitorId { get; set; }
        public AssertionType Type { get; set; }
        public string? JsonPath { get; set; }
        public AssertionOperator Operator { get; set; }
        public string ExpectedValue { get; set; } = string.Empty;
    }
}