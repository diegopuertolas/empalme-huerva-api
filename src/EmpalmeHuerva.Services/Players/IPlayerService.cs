using EmpalmeHuerva.Services.DTOs.Players;

namespace EmpalmeHuerva.Services.Players;

public interface IPlayerService
{
    Task<IEnumerable<PlayerOutDto>> GetAllPlayers(
        string? search = null,
        int? positionId = null,
        bool? isCaptain = null,
        string? orderBy = null,
        bool desc = false);
    Task<IEnumerable<PlayerOutDto>> GetPlayersByPositionId(int positionId);
    Task<PlayerOutDto?> GetPlayerById(int id);
    Task<PlayerOutDto> CreatePlayer(PlayerInDto playerInDto);
    Task UpdatePlayer(int id, PlayerInDto playerInDto);
    Task DeletePlayer(int id);
}