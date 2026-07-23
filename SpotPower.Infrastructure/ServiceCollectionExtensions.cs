using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace SpotPower.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSpotPowerSqlite(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("SpotPowerDatabase")
            ?? throw new InvalidOperationException("Connection string 'SpotPowerDatabase' was not found.");

        services.AddDbContext<SpotPowerDbContext>(options =>
            options.UseSqlite(connectionString));

        return services;
    }
}
