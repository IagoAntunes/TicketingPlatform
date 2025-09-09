using FluentValidation;
using FluentValidation.AspNetCore;
using TicketingPlatform.API.Validations;

namespace TicketingPlatform.API
{
    public static class ApiRegistation
    {
        public static IServiceCollection AddApiServices(
            this IServiceCollection services,
            IConfiguration configuration
        )
        {


            services.AddFluentValidationAutoValidation()
                   .AddValidatorsFromAssemblyContaining<RegisterUserRequestValidation>();
            return services;
        }

    }
}
