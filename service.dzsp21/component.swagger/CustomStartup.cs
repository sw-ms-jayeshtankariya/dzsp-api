using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;

using System.Reflection;

namespace component.swagger
{
    public static class CustomStartup
    {
        private static ApiAuthentication _apiAuthentication;
        private static ApiVersion _apiVersion;

        private static string XmlCommentsFilePath
        {
            get
            {
                var rootAssembly = Assembly.GetEntryAssembly();
                var hostName = rootAssembly.GetName().Name;
                return hostName + ".xml";
            }
        }

        public static IServiceCollection AddCustomSwagger(this IServiceCollection services)
        {
            var configuration = services.BuildServiceProvider().GetService<IConfiguration>();
            _apiVersion = configuration.GetSection("SwaggerSpec:Version").Get<ApiVersion>();
            services.AddVersionedApiExplorer(
                option =>
                {
                    option.GroupNameFormat = "'v'VVV";
                    option.SubstituteApiVersionInUrl = true;
                });

            services.AddApiVersioning(option => option.ReportApiVersions = true);

            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = _apiVersion.Title,
                    Version = _apiVersion.VersionNumber
                });
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    In = ParameterLocation.Header,
                    Description = "Please insert JWT with Bearer into field",
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey
                });
                c.AddSecurityRequirement(new OpenApiSecurityRequirement {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                        },
                        new string[] { }
                    }
                });
            });
            return services;
        }

        public static WebApplication UseCustomSwagger(this WebApplication app)
        {
            app.UseSwagger();
            app.UseSwaggerUI(s =>
            {
                s.SwaggerEndpoint(string.Format("/swagger/{0}/swagger.json", _apiVersion.VersionName), _apiVersion.Title + " - " + _apiVersion.VersionNumber);
                s.RoutePrefix = "";
            });
            return app;
        }
    }
}
