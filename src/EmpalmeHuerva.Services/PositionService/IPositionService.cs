using EmpalmeHuerva.Domain.Entities;
using EmpalmeHuerva.Services.DTOs.Positions;

namespace EmpalmeHuerva.Services.PositionService;

public interface IPositionService
{
    Task<IEnumerable<PositionResponseDto>> GetAllPositions();
    Task<PositionResponseDto?> GetPositionById(int id);
    Task<PositionResponseDto> CreatePosition(PositionDto createPositionDto);
    Task UpdatePosition(int id, PositionDto positionDto);
    Task DeletePosition(int id);
}