using ApiWatch.Domain.Entities;
using FluentValidation;

namespace ApiWatch.Application.Monitors.Validators
{
    internal static class MonitorRules
    {
        public const int MinIntervalSeconds = 60;
        public const int MaxIntervalSeconds = 86_400;
        public const int MinTimeoutMs = 1_000;
        public const int MaxTimeoutMs = 30_000;
        public const int MaxAssertions = 10;

        public static IRuleBuilderOptions<T, string> MonitorName<T>(this IRuleBuilder<T, string> rule) =>
            rule.NotEmpty()
                .MaximumLength(ApiMonitor.NameMaxLength);

        public static IRuleBuilderOptions<T, string> MonitorUrl<T>(this IRuleBuilder<T, string> rule) =>
            rule.NotEmpty()
                .MaximumLength(ApiMonitor.UrlMaxLength)
                .Must(BeHttpOrHttpsUrl)
                .WithMessage("'{PropertyName}' geçerli bir http veya https adresi olmalı.");

        public static IRuleBuilderOptions<T, int> MonitorInterval<T>(this IRuleBuilder<T, int> rule) =>
            rule.InclusiveBetween(MinIntervalSeconds, MaxIntervalSeconds);

        public static IRuleBuilderOptions<T, int> MonitorTimeout<T>(this IRuleBuilder<T, int> rule) =>
            rule.InclusiveBetween(MinTimeoutMs, MaxTimeoutMs);

        private static bool BeHttpOrHttpsUrl(string url) =>
            Uri.TryCreate(url, UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
    }
}