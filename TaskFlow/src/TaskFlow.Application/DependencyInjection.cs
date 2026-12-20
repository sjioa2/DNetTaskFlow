using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using TaskFlow.Application.Features.Users.CreateUser;
using TaskFlow.Application.Features.Users.GetUser;

namespace TaskFlow.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<CreateUserHandler>();
        services.AddScoped<GetUserHandler>();
        services.AddScoped<IValidator<CreateUserCommand>, CreateUserValidator>();
        return services;
    }
}
