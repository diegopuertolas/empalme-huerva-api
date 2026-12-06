using EmpalmeHuerva.Services.DTOs.Players;

namespace EmpalmeHuerva.Services.Players;

public interface IPlayerService
{
    Task<IEnumerable<PlayerOutDto>> GetAllPlayers();
    Task<PlayerOutDto?> GetPlayerById(int id);
    Task<PlayerOutDto> CreatePlayer(PlayerInDto playerInDto);
    Task UpdatePlayer(int id, PlayerInDto playerInDto);
    Task DeletePlayer(int id);
}