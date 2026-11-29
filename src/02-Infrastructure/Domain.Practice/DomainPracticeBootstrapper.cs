using Domain.Models.Logics;
using Domain.Practice.Services;
using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Domain.Practice;

public static class DomainPracticeBootstrapper
{
    public static IServiceCollection AddDomainPracticeBootstrapper(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<Data.AppDbContext>(options =>
        {
            options.UseSqlServer(configuration.GetConnectionString("Database"));
        });
        services.AddScoped<IOrderRepository, OrderRepository>();
        var config = TypeAdapterConfig.GlobalSettings;
        config.Scan(Assembly.GetExecutingAssembly()); // finds all IRegister classes

        services.AddSingleton(config);
        services.AddScoped<IMapper, ServiceMapper>();

        return services;
    }
}
