using Avtobus1.Application.Interfaces;
using Avtobus1.Infrastructure.Cache;
using Avtobus1.Infrastructure.Database;
using Avtobus1.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Avtobus1.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Database");
        services.AddDbContext<AppDbContext>(o =>
            o.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

        var redisConnection = configuration.GetConnectionString("Cache");
        services.AddStackExchangeRedisCache(o => o.Configuration = redisConnection);
        services.AddSingleton<IRedirectCache, RedirectCache>();

        services.AddScoped<IShortLinkRepository, ShortLinkRepository>();
        return services;
    }
}
