using EmpalmeHuerva.Services.DTOs.Stats;

namespace EmpalmeHuerva.Services.Stats;

public interface IStatsService
{
    Task<TeamSummaryOutDto> GetTeamSummary();
    Task<IEnumerable<PlayerRankingOutDto>> GetPlayersRanking();
}
