using ApiWatch.Application.Monitors;
using ApiWatch.Application.Monitors.Checks;
using ApiWatch.Infrastructure.Monitors;
using ApiWatch.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ApiWatch.Infrastructure

{
    public static class DependencyInjection
    {

        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            if (string.IsNullOrWhiteSpace(connectionString)) {

                throw new InvalidOperationException("'DefaultConnection' connection string bulunamadı.");
            }
            services.AddDbContext<ApiWatchDbContext>(options => options.UseNpgsql(connectionString));
            services.AddSingleton(TimeProvider.System);
            services.AddScoped<IMonitorService, MonitorService>();

            services.AddHttpClient(HttpMonitorChecker.HttpClientName, client =>
            {
                client.DefaultRequestHeaders.UserAgent.ParseAdd("ApiWatch/1.0");
                client.Timeout = Timeout.InfiniteTimeSpan;
            });
            services.AddSingleton<IMonitorChecker, HttpMonitorChecker>();
            services.AddScoped<IDueMonitorProcessor, DueMonitorProcessor>();

            return services;


        }
    } }