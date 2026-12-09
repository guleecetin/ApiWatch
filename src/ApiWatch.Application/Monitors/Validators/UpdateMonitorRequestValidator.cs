using ApiWatch.Application.Monitors.Dtos;
using FluentValidation;

namespace ApiWatch.Application.Monitors.Validators
{
    public sealed class UpdateMonitorRequestValidator : AbstractValidator<UpdateMonitorRequest>
    {
        public UpdateMonitorRequestValidator()
        {
            RuleFor(x => x.Name).MonitorName();
            RuleFor(x => x.Url).MonitorUrl();
            RuleFor(x => x.Method).IsInEnum();
            RuleFor(x => x.IntervalSeconds).MonitorInterval();
            RuleFor(x => x.TimeoutMs).MonitorTimeout();
        }
    }
}