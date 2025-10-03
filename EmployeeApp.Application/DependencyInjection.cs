using System.Reflection;
using EmployeeApp.Application.Mapping;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeeApp.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMapper();
        
        return services;
    }

    private static IServiceCollection AddMapper(this IServiceCollection services)
    {
        services.AddAutoMapper(cfg =>
        {
            cfg.AddProfile<EmployeeProfile>();
        });
        
        return services;
    }
}