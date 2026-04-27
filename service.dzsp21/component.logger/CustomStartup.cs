using Microsoft.Extensions.DependencyInjection;

using NLog.Extensions.Logging;

namespace component.logger
{
    public static class CustomStartup
    {
        public static IServiceCollection AddLogger(this IServiceCollection services)
        {
            services.AddTransient<ILogger, Logger>();
            services.AddLogging(loggingBuilder => loggingBuilder.AddNLog());
            return services;
        }
    }
}
