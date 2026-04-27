using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace component.authorization
{
    public static class CustomStartup
    {
        public static IServiceCollection AddCustomAuthorization(this IServiceCollection services)
        {
            services.AddAuthorization();

            return services;
        }

        public static IApplicationBuilder UseCustomAuthorization(this IApplicationBuilder app)
        {
            return app.UseAuthorization();
        }
    }
}
