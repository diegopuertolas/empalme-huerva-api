using EmpalmeHuerva.Domain.Entities;

namespace EmpalmeHuerva.Repositories.Players;

public interface IPlayerRepository
{
    Task<IEnumerable<Player>> GetAllPlayers();
    Task<IEnumerable<Player>> GetPlayersByPositionId(int positionId);
    Task<Player?> GetPlayerById(int id);
    Task<int> CreatePlayer(Player player);
    Task UpdatePlayer(int id, Player player);
    Task DeletePlayer(int id);
}