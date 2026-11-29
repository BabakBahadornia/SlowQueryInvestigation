using Domain.Models.Logics;
using Domain.Practice.Data;
using Domain.Practice.Data.Interceptors;
using Domain.Practice.Services;
using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Domain.Practice;

public static class DomainPracticeBootstrapper
{
    public static IServiceCollection AddDomainPracticeBootstrapper(this IServiceCollection services, IConfiguration configuration, bool isDevelopment)
    {
        services.AddSingleton<SlowQueryInterceptor>();
        services.AddDbContext<AppDbContext>((sp, options) =>
        {
            options.UseSqlServer(configuration.GetConnectionString("Database"))
           .AddInterceptors(sp.GetRequiredService<SlowQueryInterceptor>());
            if (isDevelopment)
            {
                options.LogTo(Console.WriteLine,
                    new[] { RelationalEventId.CommandExecuted },
                    LogLevel.Information);
            }

        });
        services.AddScoped<IOrderRepository, OrderRepository>();
        var config = TypeAdapterConfig.GlobalSettings;
        config.Scan(Assembly.GetExecutingAssembly()); // finds all IRegister classes

        services.AddSingleton(config);
        services.AddScoped<IMapper, ServiceMapper>();


        return services;
    }
}
