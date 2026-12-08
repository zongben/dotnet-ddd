namespace WebApi.DependencyInjections;

using WebApi.Area.User.Application.Ports;
using WebApi.Area.User.Infra;

public static class RepositoryDependencyInjection
{
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        return services;
    }
}
