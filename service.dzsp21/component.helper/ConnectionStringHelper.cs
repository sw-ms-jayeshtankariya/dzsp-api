using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

using System;

namespace component.helper
{
    public static class ConnectionStringHelper
    {
        public static string GetConnectionString(IConfiguration configuration, IWebHostEnvironment environment)
        {
            var envConnectionString = string.Empty;
            if (!environment.IsDevelopment())
            {
                envConnectionString = Environment.GetEnvironmentVariable($"{environment.EnvironmentName}_ConnectionString".ToUpper(), EnvironmentVariableTarget.Process);
                if (string.IsNullOrEmpty(envConnectionString))
                    envConnectionString = Environment.GetEnvironmentVariable($"{environment.EnvironmentName}_ConnectionString".ToUpper(), EnvironmentVariableTarget.Machine);
            }
            return $"{envConnectionString}{configuration.GetConnectionString("DefaultConnection")}";
        }
    }
}
