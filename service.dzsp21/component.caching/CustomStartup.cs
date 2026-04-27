using Microsoft.Extensions.DependencyInjection;

namespace component.caching
{
    public static class CustomStartup
    {
        public static IServiceCollection AddCaching(this IServiceCollection services)
        {
            services.AddMemoryCache();
            services.AddDistributedMemoryCache();
            return services;
        }
    }
}
