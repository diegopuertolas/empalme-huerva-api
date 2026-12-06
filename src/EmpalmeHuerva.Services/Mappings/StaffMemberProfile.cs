using AutoMapper;
using EmpalmeHuerva.Domain.Entities;
using EmpalmeHuerva.Services.DTOs.StaffMembers;

namespace EmpalmeHuerva.Services.Mappings;

public class StaffMemberProfile : Profile
{
    public StaffMemberProfile()
    {
        CreateMap<StaffMemberInDto, StaffMember>();
        CreateMap<StaffMember, StaffMemberOutDto>();
    }
}