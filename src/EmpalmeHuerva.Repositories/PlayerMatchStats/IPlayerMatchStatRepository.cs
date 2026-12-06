using EmpalmeHuerva.Domain.Entities;

namespace EmpalmeHuerva.Repositories.PlayerMatchStats;

public interface IPlayerMatchStatRepository
{
    Task<IEnumerable<PlayerMatchStat>> GetAllPlayerMatchStats();
    Task<PlayerMatchStat?> GetPlayerMatchStatById(int id);
    Task<int> CreatePlayerMatchStat(PlayerMatchStat stat);
    Task UpdatePlayerMatchStat(int id, PlayerMatchStat stat);
    Task DeletePlayerMatchStat(int id);
}
