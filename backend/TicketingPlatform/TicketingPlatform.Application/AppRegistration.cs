using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TicketingPlatform.Application.Mapping;
using TicketingPlatform.Application.Services.Implementation;
using TicketingPlatform.Application.Services.Interface;
using TicketingPlatform.Configuration;

namespace TicketingPlatform.Application
{
    public static class AppRegistration
    {
        public static IServiceCollection AddApplicationServices(
            this IServiceCollection services,
            IConfiguration configuration
        )
        {
            services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<RequestToDtoMapper>();
                cfg.AddProfile<EntityToDtoMapper>();
            });
            services.AddScoped<IJwtService, JwtService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ITicketService, TicketService>();
            services.AddScoped<IRoleService, RoleService>();
            services.AddScoped<IServiceCategoryService, ServiceCategoryService>();


            return services;
        }

    }
}
