using EmpalmeHuerva.Domain.Entities;

namespace EmpalmeHuerva.Repositories.Fans;

public interface IFansRepository
{
    Task<IEnumerable<Fan>> GetAllFans();
    Task<Fan?> GetFanById(int id);
    Task<int> CreateFan(Fan fan);
    Task UpdateFan(int id, Fan fan);
    Task DeleteFan(int id);
}