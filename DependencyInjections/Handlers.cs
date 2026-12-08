using Microsoft.Extensions.DependencyInjection;
using WebApi.Area.User.Application;

namespace WebApi.DependencyInjections;

public static class HandlerDependencyInjection
{
    public static IServiceCollection AddUserHandlers(this IServiceCollection services)
    {
        services.AddScoped<LoginHandler>();
        services.AddScoped<RegisterHandler>();
        return services;
    }
}
