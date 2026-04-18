using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using TaskSaaS.Application.Validators;

namespace TaskSaaS.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<RegisterRequestValidator>();
        return services;
    }
}