using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace component.authentication
{
    public static class CustomStartup
    {
        public static IServiceCollection AddCustomAuthentication(this IServiceCollection services)
        {
            return services;
        }

        public static IApplicationBuilder UseCustomAuthentication(this IApplicationBuilder app)
        {
            return app.UseAuthentication();
        }

    }
}
