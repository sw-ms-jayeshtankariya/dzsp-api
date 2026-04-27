using component.common.model;

using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace component.common.configuration
{
    public static class AddCorsMiddlewareExtension
    {
        public static IServiceCollection AddCorsMiddleware(this IServiceCollection services, Cors cors)
        {
            var allowedOrigins = cors.AllowOrigins.Split(',');
            services.AddCors(options =>
            {
                options.AddPolicy("AllowSpecificOrigin",
                    builder => builder.WithOrigins(allowedOrigins).SetIsOriginAllowedToAllowWildcardSubdomains()
                    .AllowAnyMethod()
                    .AllowAnyHeader()
                    );
            });

            return services;
        }

        public static IApplicationBuilder UseCorsMiddleware(this IApplicationBuilder app)
        {
            return app.UseCors("AllowSpecificOrigin");
        }
    }
}
