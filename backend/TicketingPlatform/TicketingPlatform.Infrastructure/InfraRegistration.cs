using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using TicketingPlatform.Domain.Repository;
using TicketingPlatform.Infrastructure.Repository;

namespace TicketingPlatform.Infrastructure
{
    public static class InfraRegistration
    {

        public static IServiceCollection AddInfrastructureServices(
                this IServiceCollection services,
                IConfiguration configuration
        )
        {
            services.AddScoped<IAuthRepository, AuthRepository>();
            services.AddScoped<IServiceCategoryRepository, ServiceCategoryRepository>();
            services.AddScoped<ITicketRepository, TicketRepository>();
            services.AddScoped<IRoleRepository, RoleRepository>();
            services.AddSingleton<MongoDbService>();
            services.AddSingleton<IMongoClient>(sp =>
            {
                var settings = configuration.GetSection("MongoDbSettings");
                var connectionString = settings["ConnectionString"];
                return new MongoClient(connectionString);
            });

            services.AddSingleton<IMongoDatabase>(sp =>
            {
                var client = sp.GetRequiredService<IMongoClient>();
                var databaseName = configuration["MongoDbSettings:DatabaseName"];
                if (string.IsNullOrWhiteSpace(databaseName))
                    throw new ArgumentException("DatabaseName não pode ser vazio ou nulo.", nameof(databaseName));
                var database = client.GetDatabase(databaseName);
                return database;
            });

            return services;
        }

    }
}
