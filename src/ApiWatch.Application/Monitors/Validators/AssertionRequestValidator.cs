using ApiWatch.Application.Monitors.Dtos;
using ApiWatch.Domain.Entities;
using ApiWatch.Domain.Enums;
using FluentValidation;

namespace ApiWatch.Application.Monitors.Validators
{
    public sealed class AssertionRequestValidator : AbstractValidator<AssertionRequest>
    {
        public AssertionRequestValidator()
        {
            RuleFor(x => x.Type).IsInEnum();
            RuleFor(x => x.Operator).IsInEnum();

            RuleFor(x => x.ExpectedValue)
                .NotEmpty()
                .MaximumLength(MonitorAssertion.ExpectedValueMaxLength);

            When(x => x.Type == AssertionType.StatusCode || x.Type == AssertionType.ResponseTime, () =>
            {
                RuleFor(x => x.ExpectedValue)
                    .Must(value => int.TryParse(value, out _))
                    .WithMessage("Status ve süre kurallarında beklenen değer bir tam sayı olmalı.");

                RuleFor(x => x.JsonPath)
                    .Empty()
                    .WithMessage("JsonPath sadece JSON kurallarında kullanılır.");
            });

            When(x => x.Type == AssertionType.JsonPath, () =>
            {
                RuleFor(x => x.JsonPath)
                    .NotEmpty()
                    .MaximumLength(MonitorAssertion.JsonPathMaxLength)
                    .Must(path => path is not null && path.StartsWith('$'))
                    .WithMessage("JsonPath '$' ile başlamalı. Örnek: $.data.price");
            });
        }
    }
}