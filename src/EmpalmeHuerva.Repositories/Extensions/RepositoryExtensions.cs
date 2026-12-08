using EmpalmeHuerva.Repositories.Data;
using EmpalmeHuerva.Repositories.Fans;
using EmpalmeHuerva.Repositories.Matches;
using EmpalmeHuerva.Repositories.PlayerMatchStats;
using EmpalmeHuerva.Repositories.Players;
using EmpalmeHuerva.Repositories.Positions;
using EmpalmeHuerva.Repositories.StaffMembers;
using EmpalmeHuerva.Repositories.Stats;

namespace Microsoft.Extensions.DependencyInjection;

public static class RepositoryExtensions
{
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddSingleton<IDbConnectionFactory, DbConnectionFactory>();
        services.AddScoped<IPositionRepository, PositionRepository>();
        services.AddScoped<IStaffMemberRepository, StaffMemberRepository>();
        services.AddScoped<IFanRepository, FanRepository>();
        services.AddScoped<IPlayerRepository, PlayerRepository>();
        services.AddScoped<IMatchRepository, MatchRepository>();
        services.AddScoped<IPlayerMatchStatRepository, PlayerMatchStatRepository>();
        services.AddScoped<IStatsRepository, StatsRepository>();

        return services;
    }
}