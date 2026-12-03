using EmpalmeHuerva.Services.DTOs.Positions;

namespace EmpalmeHuerva.Services.Positions;

public interface IPositionService
{
    Task<IEnumerable<PositionOutDto>> GetAllPositions();
    Task<PositionOutDto?> GetPositionById(int id);
    Task<PositionOutDto> CreatePosition(PositionInDto positionInDto);
    Task UpdatePosition(int id, PositionInDto positionInDto);
    Task DeletePosition(int id);
}