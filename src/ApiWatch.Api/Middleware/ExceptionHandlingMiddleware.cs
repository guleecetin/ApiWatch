using Microsoft.AspNetCore.Mvc;

namespace ApiWatch.Api.Middleware
{
    public sealed class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;
        private readonly IHostEnvironment _environment;

        public ExceptionHandlingMiddleware(
            RequestDelegate next,
            ILogger<ExceptionHandlingMiddleware> logger,
            IHostEnvironment environment)
        {
            _next = next;
            _logger = logger;
            _environment = environment;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
            {
                // Client bağlantıyı kendisi kesti. Bu bir hata değil, cevabı okuyacak kimse de yok.
                _logger.LogInformation(
                    "İstek client tarafından iptal edildi: {Method} {Path}",
                    context.Request.Method,
                    context.Request.Path);
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Beklenmeyen hata: {Method} {Path}",
                    context.Request.Method,
                    context.Request.Path);

                if (context.Response.HasStarted)
                {
                    // Cevabın bir kısmı zaten gönderildiyse artık değiştiremeyiz
                    throw;
                }

                var problem = new ProblemDetails
                {
                    Status = StatusCodes.Status500InternalServerError,
                    Title = "Beklenmeyen bir hata oluştu.",
                    Type = "https://tools.ietf.org/html/rfc9110#section-15.6.1",
                    Instance = context.Request.Path
                };

                problem.Extensions["traceId"] = context.TraceIdentifier;

                if (_environment.IsDevelopment())
                {
                    problem.Detail = exception.Message;
                }

                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await context.Response.WriteAsJsonAsync(
                    problem,
                    options: null,
                    contentType: "application/problem+json");
            }
        }
    }
}