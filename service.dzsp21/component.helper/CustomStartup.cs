using component.caching;
using component.helper.Interface;

using Microsoft.Extensions.DependencyInjection;

using IAccessTokenHelper = component.helper.Interface.IAccessTokenHelper;

namespace component.helper
{
    public static class CustomStartup
    {
        public static IServiceCollection AddHelpers(this IServiceCollection services)
        {
            services.AddSingleton<IAccessTokenHelper, AccessTokenHelper>();
            services.AddSingleton<IHttpClientHelper, HttpClientHelper>();
            services.AddSingleton<ICacheManager, CacheManager>();
            //services.AddSingleton<IUtilityHelper, UtilityHelper>();
            services.AddSingleton<ICryptographyHelper, CryptographyHelper>();
            services.AddTransient<AuthenticationDelegatingHandler>();
            services.AddTransient<IFileStorageHelper, FileStorageHelper>();

            services.AddHttpClient("Common.HttpClient").AddHttpMessageHandler<AuthenticationDelegatingHandler>();

            services.AddTransient<IPdfHelper, PdfHelper>();
            return services;
        }
    }
}
