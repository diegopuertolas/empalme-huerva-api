using System.Reflection;
using EmpalmeHuerva.Services.Fans;
using EmpalmeHuerva.Services.Matches;
using EmpalmeHuerva.Services.PlayerMatchStats;
using EmpalmeHuerva.Services.Players;
using EmpalmeHuerva.Services.Positions;
using EmpalmeHuerva.Services.StaffMembers;
using EmpalmeHuerva.Services.Stats;

namespace Microsoft.Extensions.DependencyInjection;

public static class ServiceExtensions
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddAutoMapper(Assembly.GetExecutingAssembly());
        services.AddScoped<IPositionService, PositionService>();
        services.AddScoped<IStaffMemberService, StaffMemberService>();
        services.AddScoped<IFanService, FanService>();
        services.AddScoped<IPlayerService, PlayerService>();
        services.AddScoped<IMatchService, MatchService>();
        services.AddScoped<IPlayerMatchStatService, PlayerMatchStatService>();
        services.AddScoped<IStatsService, StatsService>();

        return services;
    }
}