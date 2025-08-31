using EntitiesApp.Application.Interfaces;
using EntitiesApp.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace EntitiesApp.Application;

public static class Inject
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IBookService, BookService>();
        services.AddScoped<IAuthService, AuthService>();
        
        return services;
    }
}