using Microsoft.Extensions.DependencyInjection;
using WebApi.Area.User.Application.Ports;
using WebApi.Area.User.Infra;

namespace WebApi.DependencyInjections;
public static class RepositoryDependencyInjection
{
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        return services;
    }
}
