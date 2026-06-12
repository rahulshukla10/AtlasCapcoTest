using Microsoft.Extensions.DependencyInjection;
using UnitConversionAPI.Application.Interfaces;
using UnitConversionAPI.Application.Services;
using UnitConversionAPI.Domain.Interfaces;
using UnitConversionAPI.Infrastructure.Repositories;

namespace UnitConversionAPI.Infrastructure;

/// <summary>
/// Extension methods to register all infrastructure services with the DI container.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IUnitRepository, InMemoryUnitRepository>();
        return services;
    }

    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IConversionService, ConversionService>();
        return services;
    }
}
