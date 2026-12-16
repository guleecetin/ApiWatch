using ApiWatch.Domain.Enums;

namespace ApiWatch.Application.Monitors.Dtos
{
    public sealed record AssertionResponse(
        Guid Id,
        AssertionType Type,
        string? JsonPath,
        AssertionOperator Operator,
        string ExpectedValue);
}