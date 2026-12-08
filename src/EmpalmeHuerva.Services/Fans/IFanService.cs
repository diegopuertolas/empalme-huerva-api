using EmpalmeHuerva.Services.DTOs.Fans;

namespace EmpalmeHuerva.Services.Fans;

public interface IFanService
{
    Task<IEnumerable<FanOutDto>> GetAllFans();
    Task<FanOutDto?> GetFanById(int id);
    Task<FanOutDto> CreateFan(FanInDto fanInDto);
    Task UpdateFan(int id, FanInDto fanInDto);
    Task DeleteFan(int id);
}