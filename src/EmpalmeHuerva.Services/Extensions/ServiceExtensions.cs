using System.Reflection;
using EmpalmeHuerva.Services.Fans;
using EmpalmeHuerva.Services.Positions;
using EmpalmeHuerva.Services.StaffMembers;

namespace Microsoft.Extensions.DependencyInjection;

public static class ServiceExtensions
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddAutoMapper(Assembly.GetExecutingAssembly());
        services.AddScoped<IPositionService, PositionService>();
        services.AddScoped<IStaffMemberService, StaffMemberService>();
        services.AddScoped<IFanService, FanService>();

        return services;
    }
}