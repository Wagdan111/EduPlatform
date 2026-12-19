using EduPlatform.Application.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using EduPlatform.Application.Settings;
using EduPlatform.Application.Services;

namespace EduPlatform.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServices(
        this IServiceCollection services,
          IConfiguration configuration)
        {

            services.AddScoped<IAuthService, AuthService>();

            services.Configure<OtpSettings>(
            configuration.GetSection("OtpSettings"));

            return services;
        }
    }
}
