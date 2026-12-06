using EmpalmeHuerva.Domain.Entities;

namespace EmpalmeHuerva.Repositories.StaffMembers;

public interface IStaffMemberRepository
{
    Task<IEnumerable<StaffMember>> GetAllStaffMembers();
    Task<StaffMember?> GetStaffMemberById(int id);
    Task<int> CreateStaffMember(StaffMember staffMember);
    Task UpdateStaffMember(int id, StaffMember staffMember);
    Task DeleteStaffMember(int id);
}