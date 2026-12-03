using System.Reflection;
using EmpalmeHuerva.Services.Positions;

namespace Microsoft.Extensions.DependencyInjection;

public static class ServiceExtensions
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddAutoMapper(Assembly.GetExecutingAssembly());
        services.AddScoped<IPositionService, PositionService>();

        return services;
    }
}