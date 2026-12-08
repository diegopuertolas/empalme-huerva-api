using EmpalmeHuerva.Domain.Models;

namespace EmpalmeHuerva.Repositories.Stats;

public interface IStatsRepository
{
    Task<TeamSummary> GetTeamSummary();
    Task<IEnumerable<PlayerRanking>> GetPlayersRanking();
}
