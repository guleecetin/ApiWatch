using ApiWatch.Domain.Enums;

namespace ApiWatch.Application.Monitors.Dtos
{
    public sealed record AssertionRequest(
        AssertionType Type,
        string? JsonPath,
        AssertionOperator Operator,
        string ExpectedValue);
}