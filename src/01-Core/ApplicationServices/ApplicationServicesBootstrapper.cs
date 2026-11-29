using MapsterMapper;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace ApplicationServices;

public static class ApplicationServicesBootstrapper
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddMediatR(c => c.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
        return services;
    }
}
