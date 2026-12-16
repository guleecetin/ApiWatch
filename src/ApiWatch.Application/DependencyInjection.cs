using ApiWatch.Application.Monitors.Assertions;
using ApiWatch.Application.Monitors.Assertions.Evaluators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace ApiWatch.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
            services.AddSingleton<IAssertionEvaluator, StatusCodeAssertionEvaluator>();
            services.AddSingleton<IAssertionEvaluator, ResponseTimeAssertionEvaluator>();
            services.AddSingleton<IAssertionEvaluator, JsonPathAssertionEvaluator>();
            services.AddSingleton<IAssertionEngine, AssertionEngine>();

            return services;
        }
    }
}