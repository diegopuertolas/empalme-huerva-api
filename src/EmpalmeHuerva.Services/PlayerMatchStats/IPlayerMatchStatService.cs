using EmpalmeHuerva.Services.DTOs.PlayerMatchStats;

namespace EmpalmeHuerva.Services.PlayerMatchStats;

public interface IPlayerMatchStatService
{
    Task<IEnumerable<PlayerMatchStatOutDto>> GetAllPlayerMatchStats();
    Task<IEnumerable<PlayerMatchStatOutDto>> GetStatsByPlayerId(int playerId);
    Task<IEnumerable<PlayerMatchStatOutDto>> GetStatsByMatchId(int matchId);
    Task<PlayerMatchStatOutDto?> GetPlayerMatchStatById(int id);
    Task<PlayerMatchStatOutDto> CreatePlayerMatchStat(PlayerMatchStatInDto statInDto);
    Task UpdatePlayerMatchStat(int id, PlayerMatchStatInDto statInDto);
    Task DeletePlayerMatchStat(int id);
}
