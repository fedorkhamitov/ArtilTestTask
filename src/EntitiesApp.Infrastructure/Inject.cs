using EntitiesApp.Application.Interfaces;
using EntitiesApp.Infrastructure.Configurations;
using EntitiesApp.Infrastructure.Repositories;
using EntitiesApp.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace EntitiesApp.Infrastructure;

public static class Inject
{
    /// <summary>
    /// Регистрирует зависимости инфраструктурного слоя
    /// </summary>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, 
        IConfiguration configuration)
    {
        // Настройка MongoDB
        services.Configure<MongoDbSettings>(
            configuration.GetSection("MongoDbSettings"));

        services.AddSingleton<IMongoClient>(serviceProvider =>
        {
            var settings = serviceProvider.GetRequiredService<IOptions<MongoDbSettings>>().Value;
            var mongoConnectionString = configuration.GetConnectionString("MongoDB")
                                        ?? throw new InvalidOperationException("MongoDB connection string is not configured");

            var mongoClientSettings = MongoClientSettings.FromConnectionString(mongoConnectionString);
            
            // Настройки производительности и надежности
            mongoClientSettings.ServerSelectionTimeout = TimeSpan.FromSeconds(10);
            mongoClientSettings.ConnectTimeout = TimeSpan.FromSeconds(10);
            mongoClientSettings.SocketTimeout = TimeSpan.FromSeconds(30);
            mongoClientSettings.MaxConnectionPoolSize = 100;
            mongoClientSettings.MinConnectionPoolSize = 10;
            mongoClientSettings.WaitQueueTimeout = TimeSpan.FromSeconds(10);
            
            return new MongoClient(mongoClientSettings);
        });

        // Репозитории
        services.AddScoped<IBookRepository, BookRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        
        // Сервисы
        services.AddScoped<IPasswordService, PasswordService>();
        services.AddScoped<IJwtService, JwtService>();
        
        // Первичная инициализация базы данных
        services.AddScoped<DatabaseInitializer>();
        
        return services;
    }
}