using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Domain.Practice;

public static class DomainPracticeBootstrapper
{
    public static IServiceCollection AddDomainPracticeBootstrapper(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<Data.AppDbContext>(options =>
        {
            options.UseSqlServer(configuration.GetConnectionString("Database"));
        });
        return services;
    }
}
