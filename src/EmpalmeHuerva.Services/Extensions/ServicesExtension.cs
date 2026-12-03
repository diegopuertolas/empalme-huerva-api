using System.Reflection;
using EmpalmeHuerva.Services.PositionService;

namespace Microsoft.Extensions.DependencyInjection;

public static class ServicesExtension
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddAutoMapper(Assembly.GetExecutingAssembly());
        services.AddScoped<IPositionService, PositionService>();

        return services;
    }
}