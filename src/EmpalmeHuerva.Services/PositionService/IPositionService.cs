using EmpalmeHuerva.Domain.Entities;
using EmpalmeHuerva.Services.DTOs.Positions;

namespace EmpalmeHuerva.Services.PositionService;

public interface IPositionService
{
    Task<IEnumerable<Position>> GetAllPositions();
    Task<Position?> GetPositionById(int id);
    Task<Position> CreatePosition(PositionDto createPositionDto);
    Task UpdatePosition(int id, PositionDto positionDto);
    Task DeletePosition(int id);
}