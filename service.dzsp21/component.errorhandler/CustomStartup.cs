using Microsoft.AspNetCore.Builder;

namespace component.errorhandler
{
    public static class CustomStartup
    {
        public static IApplicationBuilder UseErrorHandler(this IApplicationBuilder app)
        {
            return app.UseMiddleware<GlobalExceptionHandler>();
        }
    }
}
