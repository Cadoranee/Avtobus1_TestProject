using Avtobus1.Application.Implementations;
using Avtobus1.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Avtobus1.Application;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton<IShortCodeGenerator, ShortCodeGenerator>();
        services.AddScoped<IShortLinkService, ShortLinkService>();
        return services;
    }
}
