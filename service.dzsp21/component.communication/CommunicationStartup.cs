using Microsoft.Extensions.DependencyInjection;

namespace component.communication
{
    public static class CommunicationStartup
    {
        public static IServiceCollection AddCommunicationService(this IServiceCollection services)
        {
            services.AddSingleton<IEmailService, MSGraphEmailService>();

            return services;
        }
    }
}