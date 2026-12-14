using ApiWatch.Application.Monitors.Checks;
using ApiWatch.Domain.Entities;
using ApiWatch.Domain.Enums;

namespace ApiWatch.Infrastructure.Monitors
{
    public sealed class HttpMonitorChecker : IMonitorChecker
    {
        public const string HttpClientName = "monitor-checker";

        private readonly IHttpClientFactory _httpClientFactory;
        private readonly TimeProvider _timeProvider;

        public HttpMonitorChecker(IHttpClientFactory httpClientFactory, TimeProvider timeProvider)
        {
            _httpClientFactory = httpClientFactory;
            _timeProvider = timeProvider;
        }

        public async Task<MonitorCheckResult> CheckAsync(ApiMonitor monitor, CancellationToken cancellationToken)
        {
            var startedAt = _timeProvider.GetUtcNow();
            var startTimestamp = _timeProvider.GetTimestamp();

            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeoutCts.CancelAfter(TimeSpan.FromMilliseconds(monitor.TimeoutMs));

            var client = _httpClientFactory.CreateClient(HttpClientName);
            using var request = new HttpRequestMessage(ToHttpMethod(monitor.Method), monitor.Url);

            try
            {
                using var response = await client.SendAsync(
                    request,
                    HttpCompletionOption.ResponseHeadersRead,
                    timeoutCts.Token);

                var statusCode = (int)response.StatusCode;
                var isSuccess = response.IsSuccessStatusCode;

                return new MonitorCheckResult(
                    startedAt,
                    ElapsedMs(startTimestamp),
                    statusCode,
                    isSuccess,
                    isSuccess ? null : $"Beklenmeyen status kodu: {statusCode}");
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                return new MonitorCheckResult(
                    startedAt,
                    ElapsedMs(startTimestamp),
                    null,
                    false,
                    $"{monitor.TimeoutMs} ms içinde cevap gelmedi (timeout).");
            }
            catch (HttpRequestException exception)
            {
                return new MonitorCheckResult(
                    startedAt,
                    ElapsedMs(startTimestamp),
                    null,
                    false,
                    Truncate(exception.Message, MonitorExecution.ErrorMessageMaxLength));
            }
        }

        private int ElapsedMs(long startTimestamp) =>
            (int)_timeProvider.GetElapsedTime(startTimestamp).TotalMilliseconds;

        private static HttpMethod ToHttpMethod(HttpMethodType method) => method switch
        {
            HttpMethodType.Get => HttpMethod.Get,
            HttpMethodType.Head => HttpMethod.Head,
            _ => throw new ArgumentOutOfRangeException(nameof(method), method, "Desteklenmeyen HTTP metodu.")
        };

        private static string Truncate(string value, int maxLength) =>
            value.Length <= maxLength ? value : value[..maxLength];
    }
}