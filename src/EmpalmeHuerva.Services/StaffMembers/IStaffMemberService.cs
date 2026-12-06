using EmpalmeHuerva.Services.DTOs.StaffMembers;

namespace EmpalmeHuerva.Services.StaffMembers;

public interface IStaffMemberService
{
    Task<IEnumerable<StaffMemberOutDto>> GetAllStaffMembers();
    Task<StaffMemberOutDto?> GetStaffMemberById(int id);
    Task<StaffMemberOutDto> CreateStaffMember(StaffMemberInDto staffMemberInDto);
    Task UpdateStaffMember(int id, StaffMemberInDto staffMemberInDto);
    Task DeleteStaffMember(int id);
}