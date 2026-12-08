using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using WebApi.Area.User.Contract;

namespace WebApi.DependencyInjections;

public static class ValidatorDependencyInjection
{
    public static IServiceCollection AddValidators(this IServiceCollection services)
    {
        services.AddScoped<IValidator<LoginRequest>, LoginRequestValidator>();
        services.AddScoped<IValidator<RegisterRequest>, RegisterRequestValidator>();
        return services;
    }
}
